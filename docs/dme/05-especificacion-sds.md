# 📑 Especificación Formal de Comportamiento (SDS)

## 1. Flujo de Operaciones: Grafo de Dependencias (DAG)
### 🔹 El Qué
La transición de un flujo lineal a un modelo de Dependencias Explícitas entre `ProcessSteps`. Cada operación puede tener $N$ predecesoras y $N$ sucesoras.

### 🔹 El Por Qué
La manufactura real es una red. No se puede "Ensamblar" (Op C) si el "Chasis" (Op A) y el "Motor" (Op B) no están listos. Si no hay dependencia definida, el sistema asume paralelismo por defecto.

### 🔹 El Para Qué
Para que cada planta (Tenant) modele su realidad exacta, optimizando tiempos al no bloquear tareas que pueden correr simultáneamente.

### 🔹 Reglas de Integridad en Configuración
* **Detección de Ciclos (DFS):** Es obligatorio ejecutar un algoritmo de Búsqueda en Profundidad antes de guardar cualquier cambio en el flujo. Si A depende de B y B depende de A, el sistema arroja `400 Bad Request` con el código `CIRCULAR_DEPENDENCY_DETECTED`.
* **Validación de Dominio:** Todas las dependencias deben pertenecer al mismo `ProcessId` y al mismo `TenantId`.

### 🔹 Reglas de Ejecución en Runtime
* **Criterio de Inicio (Lógica AND):** El comando `StartOperation(C)` solo es válido si:
  `NOT EXISTS (SELECT 1 FROM OrderOperations WHERE Id IN (Predecesores_de_C) AND Status != 'Finished')`.
* **Respuesta de Error:** Si hay dependencias pendientes, devolver `409 Conflict`.
* **Paralelismo Implícito:** Cualquier operación sin sucesores definidos se considera "Raíz" y se habilita apenas la orden pasa a `InProgress`.

---

## 2. Lógica de Colisión y Solapamiento de GAP
### 🔹 El Qué
Un sistema de reglas para gestionar la concurrencia entre GAPs automáticos (detectados por el sistema) y manuales (reportados por el operario).

### 🔹 El Por Qué
Si el Worker detecta un retraso de tiempo y el operario reporta simultáneamente una falla mecánica, tener dos registros de "pérdida" para el mismo lapso de tiempo duplicaría la penalización en el OEE.

### 🔹 El Para Qué
Para garantizar que el historial de desviaciones sea limpio, único por operación y que la "causa raíz" manual siempre tenga prioridad.

### 🔹 Reglas de Prioridad y Precedencia
* **Prioridad del Humano (Manual > Auto):** Si un operario reporta un GAP manual (ej. "Falla de Calidad"), el sistema debe ignorar las alertas automáticas de retraso.
* **Unicidad Temporal:** No pueden existir dos GAPs activos (`EndTime IS NULL`) para la misma `OperationId`.
* **Conversión Silenciosa:** Si el Worker detecta un retraso y ya hay un GAP activo, no crea uno nuevo. Si el operario reporta un GAP manual y ya había uno automático, el sistema cierra el automático con la fecha actual y abre el manual.

---

## 3. Reglas de Borde y Hardening

### 3.1 Consistencia del Estado: Orden vs. Operaciones
* **Regla de Avance:** Si $\exists$ al menos una operación con `Status == InProgress`, entonces `Order.Status = InProgress`.
* **Regla de Cierre:** `Order.Status = Completed` **únicamente** cuando $\forall$ operaciones tengan `Status == Finished`.

### 3.2 DAG Extendido: Manejo de Fallos y Bloqueos
* **Estados:** `Pending`, `Ready`, `InProgress`, `Blocked` (dependencia fallida), `Finished`, `Failed`.
* **Regla de Propagación:** Si la Operación A tiene como resultado `Failed`, todas sus sucesoras (B, C) pasan a `Blocked`.

### 3.3 Resolución de Concurrencia (409 Conflict)
* **Acción:** Ante un `DbUpdateConcurrencyException`, el sistema captura la excepción y retorna un `409 Conflict`.
* **Payload:** Incluye el estado actual en DB.

### 3.4 Estado de Ejecución vs. Estado Lógico
* **Status (Lógico):** `InProgress`.
* **ExecutionState (Físico):** `Running` | `Paused`. (GAP activo $\implies$ `Paused`).

### 3.5 Acciones Compensatorias (Soft Rollback)
* `RevertToReleasedCommand`: Solo si ninguna operación ha iniciado.
* `UndoStartOperationCommand`: Permitido solo si: $Now - StartTime \le 5$ min, sin GAPs, sin producción y sin sucesoras iniciadas.

### 3.6 Idempotencia y Resiliencia del Worker
* Captura de excepción de violación de índice único (`UX_ActiveGap`).

---

## 4. Modo de Fallo
* **Violación de invariante:** `DomainException` (no recoverable).
* **Violación de precondición:** `BusinessRuleException` (feedback al usuario).

## 5. Reglas de Concurrencia (409 Conflict)

### 5.1 Condiciones que disparan el error
1.  **Estado de Orden:**
    - Intentar `StartOperation` cuando Order.Status != Released
    - Intentar `CompleteOperation` cuando la orden no está en curso

2.  **Estado de Operación:**
    - Intentar `StartOperation` cuando Operation.Status != Ready
    - Intentar `CompleteOperation` cuando Operation.Status != InProgress

3.  **Asignación:**
    - Reasignar operación a usuario diferente del asignado
    - Intentar operar en operación asignada a otro usuario

4.  **Dependencias:**
    - Intentar iniciar operación con predecesoras pendientes

5.  **RowVersion:**
    - Detección de modificación externa

### 5.2 Validación específica: 5 minutos límite
```csharp
// Solo 5 minutos para deshacer
if (DateTime.UtcNow - op.StartTime > TimeSpan.FromMinutes(5))
    throw new BusinessRuleException("Time limit exceeded");
```

### 5.3 Payload del 409 Conflict
```json
{
  "code": "CONCURRENCY_VIOLATION",
  "message": "Operación no se puede iniciar. Estado actual: InProgress",
  "details": {
    "orderId": "...",
    "operationId": "...",
    "currentStatus": "InProgress",
    "currentStatusTimestamp": "2023-10-27T14:30:00Z",
    "proposedAction": "StartOperation"
  }
}
```

## 6. Catálogo de Errores

| Code | HTTP | Descripción |
|------|------|------------|
| OPERATION_NOT_READY | 409 | La operación no está lista |
| CONCURRENCY_CONFLICT | 409 | Otro usuario modificó el estado |
| WORKCENTER_BUSY | 422 | Centro de trabajo ocupado |

## 7. Contratos API

### StartOperation

Request:
{
  operationId: Guid,
  workCenterId: Guid,
  idempotencyKey: string
}

Response:
{
  operationId: Guid,
  status: "InProgress",
  executionState: "Running"
}