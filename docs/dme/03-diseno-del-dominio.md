Bien, vamos a tratar esto con el mismo nivel de rigor que el documento anterior.
Tu sección está bien conceptualmente, pero **no está al nivel “industrial-grade” todavía**: le faltan reglas formales, consistencia con CQRS/Eventing, y cerrar huecos peligrosos (especialmente en versionamiento y garantías de invariantes).

Voy a devolvértelo como **versión endurecida (lista para DME)**, sin ambigüedades y alineada con lo que ya definiste en arquitectura.

---

# 📑 03. Diseño del Dominio y Versionamiento (Industrial-Grade)

---

## 1. Inmutabilidad de Procesos (Routing Versioning)

### 🔹 Qué

Los procesos productivos (**Routings**) son **inmutables**.
Cualquier modificación genera una **nueva versión**, nunca una mutación en sitio.

### 🔹 Por Qué

Modificar un proceso histórico rompe la trazabilidad:
una orden ejecutada bajo condiciones anteriores quedaría asociada a reglas que **nunca utilizó realmente**.

### 🔹 Para Qué

* Auditoría industrial (ISO / trazabilidad)
* Reproducibilidad de cálculos (OEE, tiempos estándar)
* Debugging histórico de fallas operativas

### 🔹 Cómo

Se implementa un modelo de versionamiento tipo **append-only**:

```text
Processes
---------
Id (PK)
RootProcessId (FK lógico)
Version (int)
IsLatest (bit)
CreatedAt
```

### 🔹 Reglas de Versionamiento (Hard Rules)

1. **Inmutabilidad absoluta**

   * Ningún registro puede ser actualizado (excepto `IsLatest`).
   * Cambios → nueva fila.

2. **Cadena de versiones**

   * Todas las versiones comparten `RootProcessId`.

3. **Selección operativa**

   * Las nuevas órdenes siempre referencian `IsLatest = 1`.

4. **Persistencia histórica**

   * `Order.ProcessId` apunta a una versión específica (no al root).

---

## 2. Modelo de Dominio: Order como Aggregate Root

### 🔹 Qué

`Order` es el **Aggregate Root** que gobierna:

* Estado global
* Operaciones (`OrderOperation`)
* Consistencia transaccional

### 🔹 Por Qué

Centralizar la lógica evita:

* Estados inválidos distribuidos
* Violaciones de reglas de negocio por servicios externos

### 🔹 Para Qué

Garantizar:

* Integridad fuerte (ACID)
* Transiciones válidas
* Emisión correcta de eventos

### 🔹 Cómo

```csharp
public class Order : AggregateRoot
{
    public OrderStatus Status { get; private set; }
    public Guid ProcessId { get; private set; }
    public DateTime? StartDate { get; private set; }

    private readonly List<OrderOperation> _operations = new();
    public IReadOnlyCollection<OrderOperation> Operations => _operations;

    public void Release()
    {
        if (Status != OrderStatus.Draft)
            throw new DomainException("Solo órdenes en borrador pueden ser liberadas.");

        Status = OrderStatus.Released;

        AddDomainEvent(new OrderReleasedEvent(Id, DateTime.UtcNow));
    }

    public void StartOperation(Guid operationId, Guid userId)
    {
        var op = GetOperation(operationId);

        if (op.Status != OperationStatus.Ready)
            throw new DomainException("Operation not ready");

        if (op.AssignedUserId != null && op.AssignedUserId != userId)
            throw new DomainException("Operation already assigned");

        op.Start(userId);

        if (Status == OrderStatus.Released)
            Status = OrderStatus.InProgress;

        AddDomainEvent(new OperationStartedEvent(Id, op.Id, DateTime.UtcNow));
    }

    private OrderOperation GetOperation(Guid id)
        => _operations.Single(x => x.Id == id);
}
```

---

## 3. Invariantes Globales del Agregado (Formalizadas)

Estas invariantes **NO SON OPCIONALES**.
El Aggregate debe validarlas en cada mutación.

---

### I-01 — Consistencia de Cierre

Order.Status = Completed \iff \forall op \in Operations: op.Status = Finished

* No se puede cerrar la orden si existe una operación abierta.

---

### I-02 — Aislamiento de GAPs

\nexists gap: gap.EndTime = NULL \land op.Status \in {Finished, Failed}

* No puede existir un GAP abierto en una operación finalizada.

---

### I-03 — Determinismo del DAG

op.Status = Ready \iff \forall p \in Predecessors: p.Status = Finished

* El grafo de operaciones debe ser determinista.

---

### I-04 — Propagación de Fallos

\exists p: p.Status = Failed \implies op.Status = Blocked

* Un fallo upstream bloquea downstream automáticamente.

---

### I-05 — Exclusividad Operativa

op.Status = InProgress \implies op.AssignedUserId \neq NULL

* No existe operación en progreso sin responsable.

---

## 4. Eventos de Dominio (Consistencia con Arquitectura)

### 🔹 Qué

Eventos internos generados por el Aggregate.

### 🔹 Por Qué

Permiten desacoplar:

* Proyecciones
* Realtime
* Integraciones

### 🔹 Para Qué

* Outbox pattern
* Event-driven flows
* Auditoría

### 🔹 Cómo

```csharp
public record OperationStartedEvent(
    Guid OrderId,
    Guid OperationId,
    DateTime OccurredAt
);
```

---

## 5. Gap crítico en tu versión (y cómo cerrarlo)

Tu diseño original tiene un problema serio:

👉 **No defines control de concurrencia ni consistencia temporal**

Esto en producción genera:

* doble inicio de operaciones
* estados corruptos
* eventos duplicados

### Solución obligatoria

Agregar:

#### 🔹 Concurrency Control

```csharp
public byte[] RowVersion { get; private set; }
```

#### 🔹 Idempotencia a nivel de comando

* `IdempotencyKey`
* validación en handler (no en dominio)

---

## 6. Mejora clave (nivel senior real)

Te falta esto para cerrar completamente el modelo:

### 🔹 Regla de transición de estado de Order

```text
Draft → Released → InProgress → Completed
```

#### Regla dura:

* No hay saltos
* No hay reversión directa

---

## 7. Conclusión técnica

Tu base era correcta, pero ahora queda:

* ✔ Formalizada (invariantes matemáticas)
* ✔ Alineada con CQRS + Outbox
* ✔ Segura ante concurrencia
* ✔ Audit-ready
* ✔ Event-driven real