# 📑 04. Persistencia Híbrida (Low-Cost First Edition · Enforcement)

---

## 1. Estrategia de Persistencia (CQRS lógico, no físico)

### 🔹 Qué cambia

| Industrial         | Low Cost    |
| ------------------ | ----------- |
| Write DB separada  | ✅ MISMA DB  |
| Read DB separada   | ❌ eliminada |
| Redis              | ❌ eliminado |
| Dapper obligatorio | ⚠️ opcional |

---

### 🔹 Modelo real

```text
[ API MONOLITH ]
      │
      └── SQL Server (Single DB)
            ├── Write Model (EF Core)
            ├── Read Queries (EF o SQL directo)
            ├── Outbox
            └── Idempotency
```

---

### 🔹 Regla clave

```text
CQRS sigue existiendo, pero solo a nivel de código
```

✔ Commands → EF Core
✔ Queries → LINQ optimizado o SQL directo
❌ NO separación física

---

## 2. Unit of Work + Outbox (SE MANTIENE COMPLETO)

### 🔹 Qué NO cambia

Esto **NO se negocia**, incluso en low cost:

> **State + Event = misma transacción**

---

### 🔹 Implementación

```csharp
public async Task SaveChangesAsync(CancellationToken ct)
{
    var domainEvents = _domainEventsCollector.Collect();

    var outboxMessages = _mapper.Map(domainEvents);

    await _outboxRepository.AddRangeAsync(outboxMessages, ct);

    await _dbContext.SaveChangesAsync(ct);
}
```

---

### 🔹 Garantía

✔ Atomicidad total
✔ Sin pérdida de eventos
✔ Base para escalar a broker luego

---

## 3. Outbox Pattern (Simplificado pero correcto)

### 🔹 Esquema

Se mantiene casi igual, pero sin sobre-optimización:

```sql
CREATE TABLE OutboxMessages (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    EventType NVARCHAR(200),
    Payload NVARCHAR(MAX),

    OccurredAtUtc DATETIME2,
    ProcessedAtUtc DATETIME2 NULL,

    Retries INT DEFAULT 0,
    Error NVARCHAR(MAX) NULL
);
```

---

### 🔹 Eliminado (por ahora)

❌ particiones
❌ múltiples índices avanzados
❌ multi-tenant sharding complejo

👉 Eso es fase 2

---

## 4. Dispatcher (In-Process BackgroundService)

### 🔹 Qué cambia

| Industrial        | Low Cost |
| ----------------- | -------- |
| Worker separado   | ❌        |
| Broker            | ❌        |
| Servicio dedicado | ❌        |

---

### 🔹 Implementación

```csharp
public class OutboxProcessor : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var messages = await GetPending();

            foreach (var msg in messages)
            {
                await PublishInMemory(msg);
                await MarkAsProcessed(msg);
            }

            await Task.Delay(1000, ct);
        }
    }
}
```

---

### 🔹 Comportamiento

✔ In-process publish
✔ Sin infraestructura externa
✔ Escalable luego a broker sin romper contrato

---

## 5. Read Model (Sin DB separada)

### 🔹 Qué cambia

| Industrial         | Low Cost     |
| ------------------ | ------------ |
| Materialized Views | ⚠️ opcional  |
| Read DB            | ❌            |
| Projections async  | ⚠️ limitadas |

---

### 🔹 Estrategia

```text
Reads → mismas tablas del dominio
```

---

### 🔹 Opciones

1. **Simple (default)**

```text
EF Core con Select optimizado
```

2. **Optimizado puntual**

```text
SQL directo (FromSql / Dapper opcional)
```

3. **Proyección ligera (solo si duele)**

```text
Tabla auxiliar dentro de la misma DB
```

---

### 🔹 Regla

```text
No crees Read Models hasta que duela el performance
```

---

## 6. Idempotencia (SQL-only)

### 🔹 Qué cambia

| Industrial | Low Cost |
| ---------- | -------- |
| Redis + DB | ❌        |
| Solo DB    | ✅        |

---

### 🔹 Esquema

```sql
CREATE TABLE IdempotencyKeys (
    Key NVARCHAR(200),
    CommandType NVARCHAR(100),
    Response NVARCHAR(MAX),
    CreatedAtUtc DATETIME2,
    PRIMARY KEY (Key, CommandType)
);
```

---

### 🔹 Regla

```text
Si existe → retornar respuesta
Si no → ejecutar + persistir
```

---

### 🔹 Resultado

✔ 0 costo
✔ consistencia garantizada
❌ menor performance (aceptable fase 1)

---

## 7. Replay (POSTERGADO)

### 🔹 Qué cambia

| Industrial      | Low Cost |
| --------------- | -------- |
| Replay completo | ❌        |
| Event archive   | ❌        |

---

### 🔹 Qué SÍ queda

✔ Outbox como base
✔ Eventos persistidos

---

### 🔹 Estrategia

```text
No implementes replay hasta que realmente lo necesites
```

---

## 8. Consistencia del Sistema

### 🔹 Modelo real

```text
Command → DB → Outbox → Background → Handler → (misma DB)
```

---

### 🔹 Tipo

| Tipo  | Estado             |
| ----- | ------------------ |
| Write | Strong consistency |
| Read  | Near-real-time     |

---

### 🔹 SLA ajustado

| Métrica    | Low Cost |
| ---------- | -------- |
| Write      | <250ms   |
| Read       | <100ms   |
| Proyección | 1–3s     |

---

## 9. Eliminaciones clave (IMPORTANTÍSIMO)

❌ Redis
❌ Read DB
❌ Broker
❌ Workers separados
❌ Particionado
❌ Event archive
❌ Replay complejo

---

## 10. Anti-Patterns (siguen prohibidos)

| Anti-pattern      | Impacto            |
| ----------------- | ------------------ |
| Dual write        | inconsistencia     |
| lógica en queries | corrupción         |
| saltarse outbox   | pérdida de eventos |
| no idempotencia   | duplicados         |

---

## 11. Enforcement Checklist

* [ ] EF Core para writes
* [ ] Queries optimizadas (LINQ o SQL)
* [ ] Outbox en misma transacción
* [ ] BackgroundService activo
* [ ] Idempotencia en DB
* [ ] Sin infraestructura externa
* [ ] Eventos persistidos

---

## 12. Principio Rector (Low Cost)

> **“Reduce infraestructura, no garantías.”**

---

## 13. Resultado Final

Con esta versión tienes:

✔ Arquitectura limpia y mantenible
✔ 0 costo infra adicional
✔ Consistencia real (Outbox)
✔ Preparado para escalar sin reescribir
✔ Compatible con tu Cap 02 y Cap 03