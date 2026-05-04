# 📑 09. Resiliencia y Manejo de Fallos (Low Cost Edition)

---

## 1. Principio Fundamental

> **“El sistema no es infalible; es recuperable.”**

En esta fase, ORION no depende de infraestructura distribuida compleja, sino de mecanismos internos simples y deterministas.

---

## 2. Modelo de Consistencia (Simplificado)

### 🔹 Qué

Se usa un modelo híbrido:

* **Consistencia fuerte** → dentro del monolito (EF Core + transacciones SQL)
* **Consistencia eventual** → mediante Outbox + BackgroundService

---

### 🔹 Regla clave

> ❌ No existe coordinación distribuida
> ❌ No existe 2PC
> ✔ Todo se resuelve dentro del mismo proceso o DB

---

## 3. Retry Strategy (Básico pero suficiente)

### 🔹 Qué

Reintentos controlados para operaciones transitorias.

---

### 🔹 Implementación simple

Sin dependencias complejas (Polly opcional, pero no obligatorio):

```csharp
for (var i = 0; i < 3; i++)
{
    try
    {
        await operation();
        break;
    }
    catch when (i < 2)
    {
        await Task.Delay(200 * (i + 1));
    }
}
```

---

### 🔹 Regla

| Caso              | Acción |
| ----------------- | ------ |
| Error transitorio | Retry  |
| Error lógico      | Fail   |

---

## 4. Circuit Breaker (versión mínima)

### 🔹 Qué

Protección simple contra dependencias inestables.

---

### 🔹 Implementación low cost

```text
Si falla 5 veces consecutivas → deshabilitar temporalmente la llamada
Reintentar después de 30s
```

---

### 🔹 Estado interno

```text
OPEN → bloquea llamadas
CLOSED → operación normal
```

---

## 5. Backpressure (Control básico de carga)

### 🔹 Qué

Evitar saturación del sistema sin herramientas externas.

---

### 🔹 Estrategia low cost

* Limitar concurrencia de BackgroundServices
* Procesamiento por lotes (batch)
* Evitar loops agresivos

---

### 🔹 Ejemplo Outbox

```csharp
var batch = await db.Outbox
    .Where(x => !x.Processed)
    .Take(50)
    .ToListAsync();
```

---

## 6. Idempotencia (CORE del sistema)

### 🔹 Qué

Evitar duplicación de comandos sin Redis obligatorio.

---

### 🔹 Implementación low cost (SQL)

```sql
CREATE TABLE IdempotencyKeys (
    Key NVARCHAR(200) PRIMARY KEY,
    Response NVARCHAR(MAX),
    CreatedAtUtc DATETIME2
);
```

---

### 🔹 Flujo

```text
Request → Check DB → Exists?
   ├── Sí → Return cached response
   └── No → Execute + Save
```

---

## 7. Outbox Failure Handling

### 🔹 Qué

Manejo de errores sin broker externo.

---

### 🔹 Estrategia

```text
OutboxProcessor (BackgroundService)
   ↓
Try publish
   ↓
Success → mark processed
Fail → increment retry counter
```

---

### 🔹 Regla

| Intentos | Acción            |
| -------- | ----------------- |
| 1–3      | retry automático  |
| >3       | marcar como error |

---

## 8. Dead Letter (versión simplificada)

### 🔹 Qué

No hay broker DLQ → se usa tabla interna.

---

### 🔹 Tabla

```sql
DeadLetters
-----------
Id
Payload
Error
CreatedAtUtc
RetryCount
```

---

### 🔹 Uso

* errores persistentes del Outbox
* eventos corruptos
* fallos de serialización

---

## 9. Sagas (NO distribuidas)

### 🔹 Qué

En low cost NO hay orquestación distribuida.

---

### 🔹 Alternativa

👉 Sagas implementadas como:

* State machine dentro del monolito
* Handlers encadenados
* Domain Events internos

---

### 🔹 Ejemplo

```text
StartOperation
  ↓
OperationStartedEvent
  ↓
UpdateOeeProjection
  ↓
UpdateDashboard
```

---

## 10. Compensaciones (simplificadas)

### 🔹 Qué

Rollback lógico dentro del mismo sistema.

---

### 🔹 Ejemplo

```text
StartOperation falla →
→ marcar Operation = Failed
→ liberar recursos
```

---

## 11. Replay (limitado pero funcional)

### 🔹 Qué

Reconstrucción parcial desde Outbox.

---

### 🔹 Alcance low cost

| Tipo           | Soporte |
| -------------- | ------- |
| Partial replay | Sí      |
| Full replay    | No      |

---

### 🔹 Estrategia

* borrar read models
* re-procesar Outbox
* reconstruir projections

---

## 12. Graceful Degradation

### 🔹 Qué

El sistema sigue funcionando aunque fallen componentes secundarios.

---

### 🔹 Casos

| Falla        | Comportamiento      |
| ------------ | ------------------- |
| Read model   | mostrar “loading…”  |
| Outbox delay | operación sigue     |
| logs fail    | no afecta operación |

---

## 13. Timeout Strategy (mínimo viable)

### 🔹 Regla

Evitar bloqueos infinitos.

```text
DB: 1–2s
HTTP externo: 2–3s
Background jobs: sin timeout rígido
```

---

## 14. Failure Matrix (simplificada)

| Componente | Fallo   | Acción           |
| ---------- | ------- | ---------------- |
| Handler    | error   | fail + log       |
| Outbox     | retry   | retry + backoff  |
| DB         | timeout | retry simple     |
| Projection | error   | skip + retry job |

---

## 15. Observabilidad mínima de fallos

Sin OpenTelemetry obligatorio en esta fase.

### 🔹 Solo:

* logs estructurados (Serilog)
* correlationId
* error logs en DB o archivo

---

## 16. Auto-recuperación (básica)

### 🔹 Mecanismos reales

* restart de BackgroundService
* retry automático Outbox
* re-ejecución manual de jobs

---

## 17. Chaos Testing (light version)

### 🔹 Qué

Simulación manual de fallos.

---

### 🔹 Casos mínimos

* apagar DB temporalmente
* forzar excepción en handler
* bloquear Outbox processor

---

## 18. Anti-Patterns Prohibidos

| Anti-Pattern      | Impacto           |
| ----------------- | ----------------- |
| retry infinito    | bloqueo           |
| sin idempotencia  | duplicación       |
| depender de Redis | costo innecesario |
| DLQ distribuido   | complejidad       |
| falta de logs     | debugging difícil |

---

## 19. Enforcement Checklist

* [ ] Retry implementado en Outbox
* [ ] Idempotencia en SQL
* [ ] BackgroundServices controlados
* [ ] Failures logueados
* [ ] Circuit breaker simple activo
* [ ] Graceful degradation aplicado
* [ ] Replay parcial soportado

---

## 20. Principio Rector (Low Cost)

> **“La resiliencia no depende de infraestructura, sino de diseño determinista dentro del monolito.”**

---

## 21. Resultado

Con esta versión tienes:

✔ resiliencia sin Kafka/Redis obligatorio
✔ tolerancia a fallos realista
✔ recuperación desde DB
✔ base escalable para fase industrial
✔ costo operativo mínimo