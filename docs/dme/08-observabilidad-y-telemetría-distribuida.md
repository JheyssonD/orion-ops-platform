# 📑 08. Observabilidad y Telemetría (Low-Cost Edition · Operable)

---

## 1. Principio Fundamental

> **“Si no puedes debuggear en producción, no puedes escalar.”**

---

### 🔹 Objetivo real en fase 1

No buscas “observabilidad distribuida completa”, buscas:

```text
Visibilidad suficiente para detectar, entender y corregir fallos
```

---

## 2. Modelo Simplificado (Lo que SÍ se implementa)

| Pilar       | Estado    | Implementación  |
| ----------- | --------- | --------------- |
| Logs        | ✅         | Serilog         |
| Correlation | ✅         | Middleware      |
| Metrics     | ⚠️ básica | logs/contadores |
| Tracing     | ❌         | postergado      |

---

### 🔹 Decisión clave

❌ No OpenTelemetry
❌ No Prometheus
❌ No exporters

✅ Logs + CorrelationId = suficiente

---

## 3. Correlación (MANDATORY — NO se negocia)

### 🔹 Qué

Cada request debe tener:

* `CorrelationId`

---

### 🔹 Middleware

```csharp
public class CorrelationMiddleware
{
    public async Task Invoke(HttpContext context, RequestDelegate next)
    {
        var correlationId = context.Request.Headers["X-Correlation-Id"]
            .FirstOrDefault() ?? Guid.NewGuid().ToString();

        context.Items["CorrelationId"] = correlationId;
        context.Response.Headers["X-Correlation-Id"] = correlationId;

        await next(context);
    }
}
```

---

### 🔹 Regla crítica

```text
Todo log DEBE incluir CorrelationId
```

---

## 4. Logging Estructurado (Core del sistema)

### 🔹 Configuración mínima

```csharp
Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "ORION")
    .WriteTo.Console()
    .WriteTo.File("logs/orion-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();
```

---

### 🔹 Campos obligatorios

| Campo         | Obligatorio |
| ------------- | ----------- |
| Timestamp     | ✅           |
| Level         | ✅           |
| Message       | ✅           |
| CorrelationId | ✅           |
| TenantId      | ✅           |
| Operation     | ✅           |

---

### 🔹 Ejemplo correcto

```csharp
_logger.LogInformation(
    "StartOperation {OrderId} {TenantId}",
    request.OrderId,
    tenantId
);
```

---

### 🔹 Anti-pattern

❌ `Console.WriteLine`
❌ Logs sin contexto

---

## 5. Trazabilidad del flujo (Simulada via logs)

Aunque no tienes tracing real, puedes reconstruir flujo:

```text
[HTTP] → [Handler] → [Domain Event] → [Outbox] → [Background]
```

---

### 🔹 Cómo se logra

👉 Mismo `CorrelationId` en todos los puntos

---

### 🔹 Ejemplo real

```text
[INF] CorrelationId=abc StartOperation
[INF] CorrelationId=abc DomainEvent OperationStarted
[INF] CorrelationId=abc OutboxMessage created
[INF] CorrelationId=abc Outbox processed
```

---

## 6. Métricas (Low Cost = Derivadas de logs)

### 🔹 Qué haces en fase 1

No creas sistema de métricas, haces:

```text
Logs + conteo básico
```

---

### 🔹 Ejemplos útiles

```csharp
_logger.LogInformation("Metric CommandExecuted {Command}", "StartOperation");
_logger.LogInformation("Metric OutboxPending {Count}", pending);
_logger.LogWarning("Metric ProjectionLag {Ms}", lag);
```

---

### 🔹 Qué puedes medir indirectamente

* latencia (timestamps)
* errores
* throughput
* backlog de outbox

---

## 7. Observabilidad del Outbox (CRÍTICO)

### 🔹 Logs mínimos

```csharp
_logger.LogInformation("Outbox processing {MessageId}");
_logger.LogWarning("Outbox retry {MessageId} {RetryCount}");
_logger.LogError("Outbox failed {MessageId}");
```

---

### 🔹 Regla

```text
Si hay retries constantes → problema estructural
```

---

## 8. Observabilidad de Background Jobs

### 🔹 Qué loggear

* inicio
* fin
* duración
* errores

---

### 🔹 Ejemplo

```csharp
var start = DateTime.UtcNow;

_logger.LogInformation("OEE Calculation started");

...

_logger.LogInformation("OEE Calculation finished in {Ms}",
    (DateTime.UtcNow - start).TotalMilliseconds);
```

---

## 9. Health Checks (mínimos pero útiles)

### 🔹 Endpoint único suficiente

```text
/health
```

---

### 🔹 Validaciones básicas

* DB connection
* App alive

---

### 🔹 Implementación simple

```csharp
app.MapGet("/health", () => Results.Ok("Healthy"));
```

---

### 🔹 Low cost decision

❌ No readiness/liveness complejos
❌ No dependencias externas

---

## 10. Alerting (Manual en fase 1)

### 🔹 Qué tienes

❌ No sistema automático
✅ Revisión de logs

---

### 🔹 Qué monitorear manualmente

* errores repetidos
* outbox trabado
* latencias altas

---

### 🔹 Trigger mental

```text
Muchos logs de error seguidos → investigar
```

---

## 11. Dashboard (POSTERGADO)

### 🔹 Fase 1

❌ No Grafana
❌ No dashboards

---

### 🔹 Alternativa

👉 Leer logs directamente
👉 Filtrar por CorrelationId

---

## 12. Sampling (No necesario)

### 🔹 Regla

```text
100% logs (bajo volumen inicial)
```

---

## 13. Integración con Seguridad

Cada log debe incluir:

* `TenantId`
* `CorrelationId`

---

## 14. Enforcement Checklist (Low Cost)

* [ ] Middleware de Correlation activo
* [ ] Logs estructurados implementados
* [ ] CorrelationId en todos los logs
* [ ] Logs en handlers + outbox + jobs
* [ ] Health endpoint disponible
* [ ] Outbox loggeado
* [ ] Sin Console.WriteLine

---

## 15. Anti-Patterns Prohibidos

| Anti-pattern                 | Impacto         |
| ---------------------------- | --------------- |
| no usar CorrelationId        | imposible debug |
| logs sin contexto            | ruido inútil    |
| no loggear errores           | ceguera         |
| depender de tracing complejo | sobreingeniería |

---

## 16. Principio Rector (Low Cost)

> **“Primero entiende el sistema con logs; luego optimiza con métricas.”**

---

## 17. Resultado

Esta versión te deja:

* ✔ Debug completo con bajo costo
* ✔ Trazabilidad suficiente (sin tracing distribuido)
* ✔ Observabilidad realista para fase 1
* ✔ Base lista para OpenTelemetry en fase 2

---

## 🔥 Diferencia clave vs Industrial

| Área      | Industrial    | Low Cost       |
| --------- | ------------- | -------------- |
| Tracing   | OpenTelemetry | ❌              |
| Metrics   | Prometheus    | ❌              |
| Logs      | Serilog + Seq | Serilog básico |
| Alerting  | Automático    | Manual         |
| Dashboard | Grafana       | ❌              |
| Health    | Completo      | Básico         |

---