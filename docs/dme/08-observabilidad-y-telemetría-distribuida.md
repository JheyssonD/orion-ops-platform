# 📑 08. Observabilidad y Telemetría Distribuida 

---

## 1. Principio Fundamental

> **"Si no es observable, no existe en producción."**

Toda operación en ORION debe ser:

* **Trazable (Tracing)**
* **Medible (Metrics)**
* **Auditable (Logs)**
* **Correlacionable (CorrelationId / CausationId)**

---

## 2. Modelo de Observabilidad (3 Pilares + Correlación)

| Pilar           | Propósito                              | Tecnología    |
| --------------- | -------------------------------------- | ------------- |
| **Tracing**     | Flujo end-to-end de requests y eventos | OpenTelemetry |
| **Metrics**     | Salud y rendimiento del sistema        | Prometheus    |
| **Logs**        | Diagnóstico detallado                  | Serilog       |
| **Correlation** | Unión de todo el contexto              | CorrelationId |

---

## 3. Correlación End-to-End (MANDATORY)

### 🔹 Definición

Cada flujo (Command → Domain → Outbox → Event → Projection → UI) debe compartir:

* `CorrelationId` → agrupa el flujo completo
* `CausationId` → define la relación causal

---

### 🔹 Flujo Canonico

```text
HTTP Request
   ↓ (CorrelationId generado)
Command Handler
   ↓
Domain Event (CausationId = CommandId)
   ↓
Outbox Message
   ↓
Integration Event
   ↓
Consumer / Projection
   ↓
SignalR → UI
```

---

### 🔹 Regla Crítica

> **Ningún log, métrica o evento puede existir sin CorrelationId**

---

### 🔹 Middleware obligatorio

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

## 4. Distributed Tracing (OpenTelemetry)

### 🔹 Qué

Instrumentación completa del flujo distribuido usando **OpenTelemetry**.

---

### 🔹 Cómo (Setup obligatorio)

```csharp
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddSource("Orion.*")
            .AddSqlClientInstrumentation()
            .AddOtlpExporter();
    });
```

---

### 🔹 Naming Convention

| Tipo  | Formato                       |
| ----- | ----------------------------- |
| Trace | `orion.{context}.{operation}` |
| Span  | `handler.start-operation`     |
| DB    | `sql.query.orders-dashboard`  |

---

### 🔹 Regla

> Cada Handler, Job y Consumer debe crear un `Activity` explícito.

---

### 🔹 Ejemplo

```csharp
using var activity = _activitySource.StartActivity("handler.start-operation");

activity?.SetTag("order.id", request.OrderId);
activity?.SetTag("machine.id", request.MachineId);
activity?.SetTag("tenant.id", tenantId);
```

---

## 5. Logging Estructurado (Serilog)

### 🔹 Definición

Logs estructurados en JSON con contexto enriquecido.

---

### 🔹 Configuración

```csharp
Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "ORION")
    .WriteTo.Console()
    .WriteTo.Seq("http://seq:5341")
    .CreateLogger();
```

---

### 🔹 Campos obligatorios

| Campo           | Descripción  |
| --------------- | ------------ |
| `Timestamp`     | Fecha        |
| `Level`         | Nivel        |
| `Message`       | Mensaje      |
| `CorrelationId` | Trazabilidad |
| `TenantId`      | Aislamiento  |
| `UserId`        | Actor        |
| `Operation`     | Acción       |

---

### 🔹 Ejemplo

```csharp
_logger.LogInformation("Operation started {OrderId} {MachineId}",
    request.OrderId,
    request.MachineId);
```

---

### 🔹 Anti-Pattern

❌ Logs en texto plano
✔ Logs estructurados con contexto

---

## 6. Métricas (Prometheus / OpenTelemetry Metrics)

### 🔹 Qué

Medición cuantitativa del sistema.

---

### 🔹 Métricas Core

| Métrica                      | Tipo      | Descripción           |
| ---------------------------- | --------- | --------------------- |
| `orion_commands_total`       | Counter   | Total commands        |
| `orion_command_duration_ms`  | Histogram | Latencia              |
| `orion_outbox_pending`       | Gauge     | Mensajes pendientes   |
| `orion_projection_lag_ms`    | Gauge     | Delay de proyecciones |
| `orion_oee_calculation_time` | Histogram | Tiempo cálculo        |

---

### 🔹 Ejemplo

```csharp
_commandCounter.Add(1,
    new("command", "StartOperation"),
    new("tenant", tenantId.ToString()));
```

---

### 🔹 SLO Enforcement

| Métrica         | Umbral  |
| --------------- | ------- |
| Command latency | < 150ms |
| Projection lag  | < 1s    |
| Outbox delay    | < 500ms |

---

## 7. Observabilidad del Outbox (Crítico)

### 🔹 Métricas obligatorias

* `outbox_unprocessed_count`
* `outbox_retry_count`
* `outbox_poison_count`

---

### 🔹 Regla

> Si `outbox_unprocessed > threshold` → alerta crítica

---

## 8. Observabilidad de Projections

### 🔹 Qué medir

* Lag entre `eventTime` y `computedTime`
* Throughput de eventos
* Fallos de proyección

---

### 🔹 Regla

> Projection Lag > 10s → activar modo degradado

---

## 9. Health Checks (Auto-Healing Entry Point)

### 🔹 Endpoints obligatorios

```text
/health/live
/health/ready
/health/deep
```

---

### 🔹 Validaciones

| Check  | Validación     |
| ------ | -------------- |
| DB     | Conexión       |
| Broker | Conectividad   |
| Redis  | Disponibilidad |
| Outbox | Backlog        |

---

## 10. Alerting (Actionable Observability)

### 🔹 Niveles

| Nivel    | Acción           |
| -------- | ---------------- |
| Warning  | Log + Métrica    |
| Critical | Alerta inmediata |
| Fatal    | Circuit Breaker  |

---

### 🔹 Casos críticos

| Evento               | Acción             |
| -------------------- | ------------------ |
| Projection Lag > 10s | UI degraded mode   |
| Outbox stuck         | Restart dispatcher |
| Error rate > 5%      | Alert              |

---

## 11. Dashboard de Observabilidad (Obligatorio)

### 🔹 Vistas mínimas

* Command Latency
* Event Throughput
* Projection Lag
* OEE Processing Time
* Error Rate

---

## 12. Sampling Strategy

### 🔹 Regla

* 100% tracing en:

  * Commands críticos
  * Errores
* 10–20% en tráfico normal

---

## 13. Integración con Seguridad (Cap 07)

Toda telemetría debe incluir:

* `TenantId`
* `CorrelationId`
* `UserId`

---

## 14. Enforcement Checklist

* [ ] Middleware de Correlation activo
* [ ] OpenTelemetry configurado
* [ ] Logs estructurados implementados
* [ ] Métricas expuestas
* [ ] Health checks funcionando
* [ ] Outbox monitoreado
* [ ] Projection lag medido
* [ ] Alertas configuradas
* [ ] CorrelationId en toda la telemetría

---

## 15. Anti-Patterns Prohibidos

| Anti-Pattern         | Impacto                |
| -------------------- | ---------------------- |
| Logs sin contexto    | Debug imposible        |
| No usar tracing      | Ceguera operativa      |
| Métricas incompletas | Decisiones incorrectas |
| Sin CorrelationId    | No trazabilidad        |
| Health checks falsos | Falsa estabilidad      |

---

## 16. Principio Rector de Observabilidad

> **"ORION no reacciona al fallo; lo anticipa, lo mide y lo corrige antes de impactar la operación."**

---

## 17. Resultado Operativo

Con este modelo:

✔ Puedes reconstruir cualquier flujo completo
✔ Detectas problemas antes que el usuario
✔ Aíslas fallos en segundos
✔ Garantizas cumplimiento de SLOs
✔ Tienes trazabilidad industrial real
