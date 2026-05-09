# 🔧 📑 03 — Diseño del Dominio (Low-Cost First Edition)

---

## 1. Inmutabilidad de Procesos (Routing Versioning)

### 🔹 Qué

Los procesos productivos (**Routing / Process**) son **inmutables y versionados** bajo un modelo **append-only**.

### 🔹 Por Qué

Incluso en low-cost:

* romper histórico = romper OEE
* rompe auditoría
* rompe debugging

👉 Esto NO depende de infraestructura, es puro dominio.

---

### 🔹 Cómo (sin cambios)

```text
Processes
---------
Id (PK)
RootProcessId
Version
IsLatest
CreatedAtUtc
CreatedBy
```

---

### 🔹 Reglas (se mantienen 100%)

1. ❌ Prohibido UPDATE (excepto `IsLatest`)
2. ✅ Nueva versión siempre
3. ✅ Orders apuntan a versión específica
4. ✅ Nuevas órdenes usan `IsLatest`

---

## 2. Aggregate Root: Order

### 🔹 Qué

`Order` sigue siendo la **única frontera de consistencia**

👉 Esto NO cambia en low-cost

---

### 🔹 Responsabilidades

* Estado (`OrderStatus`)
* Operaciones
* DAG
* Emisión de eventos

---

### 🔹 Exclusiones (se mantienen)

* GAPs
* OEE
* Proyecciones
* Auditoría técnica

👉 Esto evita acoplamiento incluso en monolito

---

## 3. Máquina de Estados (FSM)

```text
Draft → Released → InProgress → Completed
```

### 🔹 Reglas

* ❌ No saltos
* ❌ No rollback directo
* ❌ No cerrar con operaciones abiertas

👉 Sin cambios

---

## 4. Invariantes del Dominio (SIN CAMBIOS)

Esto es lo más importante:

👉 **NO se toca nada aquí**

---

### I-01 — Cierre consistente

```text
Order.Status = Completed ⇔ ∀ op: Finished
```

---

### I-02 — GAP isolation

```text
No GAP activo en operación cerrada
```

---

### I-03 — DAG determinista (Grafo de Dependencias)

```text
Ready ⇔ (Predecesores Requeridos Terminados) AND (Bloqueos Externos Liberados)
```

👉 El bloqueo NO es secuencial por posición en la ruta. Es un grafo (DAG) donde una operación puede tener múltiples requerimientos explícitos y ser bloqueada por múltiples dependencias externas.

---

### I-04 — Propagación de fallo

```text
Fallo → bloqueo
```

---

### I-05 — Exclusividad

```text
InProgress ⇒ usuario asignado
```

---

## 5. Modelo de Tiempo (Se mantiene EXACTO)

```csharp
public interface IClock
{
    DateTime UtcNow { get; }
}
```

### 🔹 Regla

❌ `DateTime.Now` prohibido
✅ `IClock` obligatorio

👉 Esto es independiente del costo

---

## 6. Concurrencia (Ajuste leve)

### 🔹 Se mantiene

```csharp
public byte[] RowVersion { get; private set; }
```

---

### 🔹 Ajuste low-cost

| Escenario         | Resultado              |
| ----------------- | ---------------------- |
| conflicto API     | 409                    |
| conflicto interno | retry simple (máx 2–3) |
| DLQ               | ❌ NO aplica aún        |

👉 Eliminas DLQ porque no hay broker

---

## 7. Idempotencia (Se mantiene)

### 🔹 Ubicación

Application Layer (correcto)

---

### 🔹 Contrato

```text
TenantId + Command + IdempotencyKey
```

---

### 🔹 Cambio low-cost

👉 Persistido en **tabla SQL simple** (no Redis)

---

## 8. Eventos de Dominio (Simplificados)

Aquí sí hay ajuste importante:

---

### 🔹 Antes (implícito distribuido)

* Domain Events
* Integration Events
* Versioning

---

### 🔹 Ahora (low-cost real)

```text
Domain Events internos solamente
```

---

### 🔹 Ejemplo (igual)

```csharp
public record OperationStartedDomainEvent(
    Guid OrderId,
    Guid OperationId,
    DateTime OccurredAtUtc
);
```

---

### 🔹 Regla

```text
Eventos NO salen del proceso en fase 1
```

👉 Solo activan lógica interna (Outbox + handlers)

---

## 9. Secuencia de Ejecución (Ajustada)

```text
Command
 ↓
Handler
 ↓
Aggregate
 ↓
Domain Event
 ↓
SaveChanges (incluye Outbox)
 ↓
Commit
 ↓
BackgroundService procesa evento
```

👉 Cambio clave: **todo in-process**

---

## 10. Aggregate (Código — ajuste mínimo)

Solo un cambio importante:

👉 El Aggregate **no conoce infraestructura**

---

### 🔹 Código final

```csharp
public class Order : AggregateRoot
{
    public OrderStatus Status { get; private set; }
    public Guid ProcessId { get; private set; }
    public byte[] RowVersion { get; private set; }

    private readonly List<OrderOperation> _operations = new();

    public void StartOperation(Guid operationId, Guid userId, IClock clock)
    {
        var op = GetOperation(operationId);

        if (op.Status != OperationStatus.Ready)
            throw new DomainException("Operation not ready");

        if (op.AssignedUserId is not null && op.AssignedUserId != userId)
            throw new DomainException("Operation already assigned");

        op.Start(userId, clock.UtcNow);

        if (Status == OrderStatus.Released)
            Status = OrderStatus.InProgress;

        AddDomainEvent(new OperationStartedDomainEvent(
            Id,
            op.Id,
            clock.UtcNow
        ));
    }
}
```

👉 Esto ya está perfecto, no se simplifica

---

## 11. Anti-Patterns (Se mantienen TODOS)

👉 No cambian

Esto define la calidad del sistema

---

## 12. Checklist (igual)

👉 No simplificar

---

## 13. Principio Rector (ajuste mínimo)

```text
El dominio no depende de infraestructura.
El costo se reduce afuera, no dentro del modelo.
```

---

## 14. Qué SÍ cambió vs industrial

| Elemento              | Cambio           |
| --------------------- | ---------------- |
| Eventos               | solo internos    |
| DLQ                   | eliminado        |
| Retries               | simples          |
| Infra distribuida     | eliminada        |
| Versionado de eventos | no necesario aún |

---

## 15. Qué NO cambió (lo importante)

* Aggregate Root
* Invariantes
* FSM
* IClock
* RowVersion
* Idempotencia conceptual
* Event-driven interno
