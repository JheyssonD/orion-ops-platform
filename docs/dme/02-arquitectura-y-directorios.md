# 🔧 📑 02 — Arquitectura de Software (Low-Cost First Edition)

---

## 1. Patrón Arquitectónico Base

### 🔹 Qué

**Modular Monolith + Vertical Slice Architecture (VSA) + CQRS lógico**

### 🔹 Por Qué

Se busca:

* Alta cohesión por caso de uso
* Bajo acoplamiento entre módulos
* Evolución progresiva hacia arquitectura distribuida sin reescritura

### 🔹 Para Qué

Permitir:

* Desarrollo rápido sin overhead de infraestructura
* Control total del dominio desde el día 1
* Escalabilidad arquitectónica futura

### 🔹 Cómo

Cada funcionalidad se implementa como un **slice vertical completo**:

```text
Endpoint → Handler → Aggregate → EF Core → Outbox
```

---

## 2. Estrategia de Consistencia

| Contexto                        | Consistencia      | Latencia |
| ------------------------------- | ----------------- | -------- |
| **Commands (Orders, Machines)** | Strong (ACID)     | < 250ms  |
| **Lecturas simples**            | Strong (misma DB) | < 120ms  |
| **OEE / Métricas**              | Eventual          | < 3–5s   |
| **UI (Polling)**                | Eventual          | 3–5s     |

---

## 3. CQRS (Versión Low-Cost)

### 🔹 Definición

```text
CQRS es LÓGICO, no físico en fase inicial
```

### 🔹 Implementación

| Tipo     | Tecnología                | Regla        |
| -------- | ------------------------- | ------------ |
| Commands | EF Core                   | Mutan estado |
| Queries  | EF Core (LINQ optimizado) | Read-only    |

### 🔹 Restricciones

* ❌ NO múltiples bases de datos
* ❌ NO Dapper (fase 1)
* ❌ NO pipelines separados

👉 La separación es conceptual, no de infraestructura

---

## 4. Data Ownership (Source of Truth)

| Entidad       | Dueño (Write)  | Lectura            |
| ------------- | -------------- | ------------------ |
| Order         | Aggregate Root | Query directa      |
| Machine State | Aggregate Root | Query directa      |
| OEE           | Calculado      | Query / Background |
| GAPs          | Derivado       | Query              |

👉 Siempre:

```text
El estado válido vive en el Aggregate Root
```

---

## 5. Estructura de Directorios (Simplificada y Ejecutable)

```text
orion-ops-platform/
│
├── services/
│   ├── api/
│   │   ├── Orion.Api/
│   │   │   ├── Features/
│   │   │   │   ├── Commands/
│   │   │   │   │   ├── Orders/
│   │   │   │   │   │   ├── StartOperation/
│   │   │   │   │   │   │   ├── Command.cs
│   │   │   │   │   │   │   ├── Handler.cs
│   │   │   │   │   │   │   ├── Validator.cs
│   │   │   │   │   │   │   ├── Endpoint.cs
│   │   │   │   │   │   │   └── Mapping.cs
│   │   │   │   │   │   └── ...
│   │   │   │   │   └── WorkCenters/
│   │   │   │   │
│   │   │   │   ├── Queries/
│   │   │   │   │   ├── OrdersDashboard/
│   │   │   │   │   │   ├── Query.cs
│   │   │   │   │   │   ├── Handler.cs
│   │   │   │   │   │   ├── Response.cs
│   │   │   │   │   │   └── Endpoint.cs
│   │   │   │   │   └── ...
│   │   │   │   │
│   │   │   │   └── Shared/
│   │   │   │       ├── Middleware/
│   │   │   │       ├── Idempotency/
│   │   │   │       └── Behaviors/
│   │   │
│   │   ├── Orion.Domain/
│   │   │   ├── Aggregates/
│   │   │   ├── Entities/
│   │   │   ├── ValueObjects/
│   │   │   ├── Events/
│   │   │   └── Rules/
│   │   │
│   │   ├── Orion.Infrastructure/
│   │   │   ├── Persistence/
│   │   │   │   ├── EF/
│   │   │   │   └── Migrations/
│   │   │   ├── Outbox/
│   │   │   ├── Idempotency/
│   │   │   └── Logging/
│   │   │
│   │   └── Orion.Tests/
│
└── ui/                                # Frontend (Angular 22)
    └── orion-ui/
        ├── features/
        │   ├── orders/                # Escritura (Consume Commands API)
        │   ├── orders-dashboard/      # Lectura (Consume Queries API)
        │   ├── hourly-production/     # Lectura (Consume Queries API)
        │   ├── oee-dashboard/         # Lectura (Consume Queries API)
        │   └── gap-dashboard/         # Lectura (Consume Queries API)
        │   └── ...
```

### 🔹 Eliminado en fase 1

* ❌ Dapper
* ❌ Read DB separada
* ❌ Jobs como proyecto independiente
* ❌ Broker
* ❌ Redis
* ❌ SignalR

---

## 6. Arquitectura de Eventos (In-Process)

### 🔹 Modelo

```text
Domain Event → Outbox → BackgroundService → Handler en memoria
```

### 🔹 Flujo

1. Command llega al Handler
2. Aggregate ejecuta lógica
3. Se genera Domain Event
4. SaveChanges persiste:

   * Estado
   * Outbox
5. BackgroundService procesa Outbox
6. Ejecuta handlers internos

---

## 7. Outbox Pattern (Obligatorio)

### 🔹 Propósito

Evitar **Dual Writes** y garantizar consistencia eventual

### 🔹 Implementación

```text
Outbox dentro de la MISMA base de datos
```

```csharp
public class OutboxProcessor : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            // leer mensajes no procesados
            // ejecutar handlers
            // marcar como procesados
        }
    }
}
```

👉 No hay broker en fase 1
👉 Todo ocurre in-process

---

## 8. Idempotencia (Centralizada en DB)

```sql
IdempotencyKeys
----------------
Key (PK)
Response
CreatedAt
```

### 🔹 Regla obligatoria

```text
Todo Command crítico debe validar idempotencia antes de ejecutarse
```

---

## 9. Procesamiento Asíncrono (Sin Infra Extra)

### 🔹 Estrategia

```text
BackgroundService dentro del API
```

### 🔹 Casos

* Outbox processing
* Cálculo de OEE pesado
* Limpieza de datos

---

## 10. OEE y Métricas

### 🔹 Estrategia híbrida

| Tipo     | Ejecución  |
| -------- | ---------- |
| Simple   | Inline     |
| Complejo | Background |

👉 No se construyen pipelines complejos aún

---

## 11. Cache

```text
IMemoryCache
```

👉 Sin Redis en fase inicial

---

## 12. Realtime

```text
Polling desde UI cada 3–5s
```

👉 SignalR se introduce en fase 2

---

## 13. Observabilidad

### 🔹 Implementación

* Logs estructurados (Serilog)
* CorrelationId obligatorio
* Logs en consola + archivo

👉 OpenTelemetry queda diseñado pero no desplegado

---

## 14. Multitenancy

```text
TenantId obligatorio en todas las entidades
```

👉 No se simplifica (es crítico desde el inicio)

---

## 15. Performance Budget (Low-Cost Realista)

| Operación   | Latencia |
| ----------- | -------- |
| API Command | < 250ms  |
| Queries     | < 120ms  |
| OEE         | < 3–5s   |
| UI Refresh  | 3–5s     |

---

## 16. Estrategia de Evolución

### 🟢 Fase 1 — Low Cost

* Monolito
* EF Core
* Outbox local
* BackgroundService
* Polling

---

### 🟡 Fase 2 — Escala Media

* Dapper
* Redis
* SignalR
* Read DB

---

### 🔴 Fase 3 — Industrial

* Kafka / RabbitMQ
* Workers separados
* OpenTelemetry
* Escalado horizontal

---

## 17. Reglas No Negociables

❗ No se simplifican aunque sea low-cost:

* Aggregate Root como única fuente de verdad
* Invariantes del dominio
* Outbox Pattern
* Idempotencia
* CorrelationId / CausationId
* CQRS lógico

---

## 18. Anti-Patterns Prohibidos

| Anti-Pattern                | Impacto                |
| --------------------------- | ---------------------- |
| Bypass del dominio          | Corrupción de estado   |
| Fat Handler                 | Lógica inconsistente   |
| Dual Writes                 | Inconsistencia crítica |
| Cross-aggregate transaction | Deadlocks              |
| Ignorar TenantId            | Fuga de datos          |

---

## 19. Principio Rector

```text
La arquitectura no se simplifica eliminando reglas,
sino reduciendo infraestructura sin comprometer invariantes.
```

---

## ✔️ Resultado Final

Esta arquitectura:

* ✅ Es implementable hoy sin costo
* ✅ Mantiene principios industriales reales
* ✅ Evita sobreingeniería
* ✅ Permite escalar sin reescribir

---
