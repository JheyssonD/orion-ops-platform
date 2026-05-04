# 📑 09. Background Processing & Jobs (Low Cost Edition)

---

## 1. Principio Fundamental

> **“El procesamiento asíncrono no es opcional; es desacople controlado dentro del mismo proceso.”**

---

## 2. Estrategia Low Cost

### 🔹 Qué cambia vs industrial

| Industrial                 | Low Cost                 |
| -------------------------- | ------------------------ |
| Workers separados          | BackgroundService en API |
| Broker (Kafka/Rabbit)      | ❌ No usado               |
| Procesos distribuidos      | In-process               |
| Alta complejidad operativa | Simplicidad controlada   |

---

### 🔹 Modelo final

```text
API (Monolito)
   │
   ├── Command → Outbox (DB)
   │
   └── BackgroundService
         ├── Outbox Processor
         ├── Projections
         └── OEE Jobs
```

---

## 3. Tipos de Jobs (Clasificación)

### 🔹 1. Outbox Processor (CRÍTICO)

Responsable de:

* leer Outbox
* ejecutar handlers internos
* marcar mensajes como procesados

---

### 🔹 2. Projection Jobs

Responsable de:

* actualizar dashboards
* mantener read models

---

### 🔹 3. OEE Jobs

Responsable de:

* cálculos pesados
* recomputación por late events
* snapshots

---

### 🔹 4. Maintenance Jobs (Opcional)

* limpieza de Outbox
* TTL de idempotencia
* archivado básico

---

## 4. Outbox Processor (Implementación Base)

```csharp
public class OutboxProcessor : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();

            var processor = scope.ServiceProvider
                .GetRequiredService<IOutboxApplicationService>();

            await processor.ProcessAsync(ct);

            await Task.Delay(1000, ct); // polling
        }
    }
}
```

---

### 🔹 Algoritmo

```text
SELECT TOP N WHERE ProcessedAt IS NULL
   ↓
Deserialize
   ↓
Execute Handler (in-process)
   ↓
Mark Processed
   ↓
Retry si falla
```

---

### 🔹 Reglas

* batch pequeño (50–100)
* retry simple (3–5)
* sin paralelismo agresivo (fase 1)

---

## 5. Execution Model (Single Process Event Flow)

```text
Command
  ↓
Aggregate
  ↓
Domain Event
  ↓
Outbox (DB)
  ↓
BackgroundService
  ↓
Handler interno
  ↓
Projection / OEE
```

---

## 6. Scheduling Strategy

### 🔹 Tipos

| Tipo      | Estrategia                 |
| --------- | -------------------------- |
| Near-real | polling (1–3s)             |
| Batch     | intervalo fijo (30s–5min)  |
| Recompute | trigger por evento (dirty) |

---

### 🔹 Ejemplo

```csharp
await Task.Delay(TimeSpan.FromSeconds(2), ct);
```

---

## 7. Control de Carga (CRÍTICO)

### 🔹 Problema

Sin control → el BackgroundService puede saturar la DB.

---

### 🔹 Soluciones Low Cost

* limitar batch size
* delay dinámico simple
* backoff en error

---

### 🔹 Ejemplo

```csharp
if (processed == 0)
    await Task.Delay(3000, ct);
```

---

## 8. Manejo de Errores (Simplificado)

### 🔹 Estrategia

```text
Error → Retry → Persistir error → Continuar
```

---

### 🔹 Tabla Outbox extendida

```text
Retries
Error
ProcessedAtUtc
```

---

### 🔹 Regla

* ≤ 3 intentos → retry
* > 3 → marcar error (no bloquear pipeline)

---

## 9. Idempotencia en Jobs

### 🔹 Problema

El mismo evento puede procesarse más de una vez.

---

### 🔹 Solución

Handlers deben ser **idempotentes**.

---

### 🔹 Ejemplo

```csharp
if (snapshotAlreadyUpdated)
    return;
```

---

## 10. Projections (Low Cost)

### 🔹 Qué cambia

| Industrial        | Low Cost          |
| ----------------- | ----------------- |
| Read DB separado  | MISMA DB          |
| Workers dedicados | BackgroundService |

---

### 🔹 Regla

```text
Projection = UPSERT determinista
```

---

## 11. OEE Jobs (Híbrido)

### 🔹 Estrategia

```text
Simple → inline (handler)
Complejo → BackgroundService
```

---

### 🔹 Ejemplo

```csharp
if (datasetSize < threshold)
    CalculateInline();
else
    QueueForBackground();
```

---

## 12. Late Events Handling

### 🔹 Flujo

```text
Evento tardío
   ↓
Detectar bucket
   ↓
Marcar snapshot Dirty
   ↓
Job recalcula
```

---

## 13. Consistencia

| Tipo        | Garantía                   |
| ----------- | -------------------------- |
| Write       | ACID                       |
| Jobs        | eventual consistency       |
| Projections | eventualmente consistentes |

---

## 14. Observabilidad mínima (Low Cost)

### 🔹 Logs obligatorios

* JobName
* ExecutionTime
* Errors
* ProcessedCount

---

### 🔹 Ejemplo

```csharp
_logger.LogInformation("Outbox processed {Count}", count);
```

---

## 15. Anti-Patterns Prohibidos

| Anti-pattern              | Impacto                 |
| ------------------------- | ----------------------- |
| lógica de negocio en jobs | rompe dominio           |
| jobs sin idempotencia     | duplicación             |
| loops sin delay           | saturación CPU/DB       |
| paralelismo sin control   | deadlocks               |
| jobs acoplados entre sí   | complejidad innecesaria |

---

## 16. Enforcement Checklist

* [ ] OutboxProcessor implementado
* [ ] BackgroundService único (inicio)
* [ ] Polling controlado
* [ ] Handlers idempotentes
* [ ] Retry simple configurado
* [ ] Projections deterministas (UPSERT)
* [ ] OEE pesado fuera del request
* [ ] Logs mínimos implementados

---

## 17. Evolución (Diseñado para escalar)

### 🟢 Fase 1 (actual)

* BackgroundService único
* In-process handlers

---

### 🟡 Fase 2

* separar Projection Job
* paralelismo controlado
* Redis (locks)

---

### 🔴 Fase 3

* Workers independientes
* Kafka / RabbitMQ
* Escalado horizontal

---

## 18. Principio Rector

> **“El sistema procesa primero correctamente, luego rápido y finalmente distribuido.”**

---

## 19. Resultado

Con este capítulo tienes:

* ✔ Procesamiento asíncrono sin infraestructura externa
* ✔ Outbox completamente funcional
* ✔ Proyecciones consistentes
* ✔ OEE desacoplado del request
* ✔ Base directa para escalar a arquitectura distribuida
