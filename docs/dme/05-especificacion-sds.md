# 📑 05. Especificación Formal de Comportamiento (SDS · Low-Cost First Edition)

---

## 1. API Contracts (Superficie Pública)

### 🔹 Qué se mantiene

✔ Versionado por URL
✔ Contratos explícitos
✔ Inmutabilidad de versiones

---

### 🔹 Regla

```text
/api/v{version}/{bounded-context}/{feature}
```

✔ Igual que industrial
❌ Sin versionado por headers (innecesario fase 1)

---

### 🔹 Regla dura

* ❌ No breaking changes en v1
* ✅ Cambios incompatibles → v2
* ✅ Campos nuevos → opcionales

---

## 2. Modelo: Command vs Query (SIN CAMBIO CONCEPTUAL)

| Tipo    | Naturaleza | Garantía            |
| ------- | ---------- | ------------------- |
| Command | Mutación   | ACID + Idempotencia |
| Query   | Lectura    | Near-real-time      |

---

### 🔹 Ajuste clave

```text
Eventual consistency existe, pero todo vive en la misma DB
```

👉 No hay Read DB separada aún

---

## 3. Command Contract (SE MANTIENE COMPLETO)

Sigue siendo obligatorio:

```text
PreConditions
PostConditions
SideEffects
Events Emitted
Idempotency Behavior
```

👉 Esto NO se simplifica (es core del sistema)

---

## 4. Ejemplo: StartOperation (Ajustado)

---

### 🔹 Endpoint

```http
POST /api/v1/orders/start-operation
```

---

### 🔹 Request

```json
{
  "orderId": "guid",
  "operationId": "guid",
  "machineId": "guid"
}
```

---

### 🔹 Headers

```http
X-Idempotency-Key: string
Authorization: Bearer JWT
```

---

### 🔹 Pre-condiciones

1.  **Estado de la Orden**: Debe ser `Released` o `InProgress`.
2.  **Restricciones de Precedencia (Dual Logic)**:
    *   **Inbound**: Todos los pasos listados como `Required` deben estar `Completed` o `Skipped`.
    *   **Outbound**: Todos los pasos que listan a este como `Blocking` deben estar `Completed` o `Skipped`.
3.  **Estado del Operador**: Debe estar logueado y asignado a la planta.

---

### 🔹 Post-condiciones

(SIN CAMBIO)

---

### 🔹 Eventos

```text
OperationStartedDomainEvent
```

---

### 🔹 Side Effects (LOW COST)

```text
✔ Outbox insert (misma DB)
✔ BackgroundService procesa evento
❌ Realtime (no SignalR aún)
❌ Broker externo
```

---

### 🔹 Respuesta (ajuste importante)

```http
200 OK
```

```json
{
  "operationId": "guid",
  "status": "InProgress"
}
```

---

### 🔥 Cambio clave

❗ En low cost:

```text
202 Accepted → NO tiene sentido sin procesamiento distribuido
```

👉 Usas `200 OK` porque el commit ya ocurrió

---

## 5. Idempotencia (SQL-only)

---

### 🔹 Qué cambia

| Industrial | Low Cost |
| ---------- | -------- |
| Redis + DB | ❌        |
| Solo DB    | ✅        |

---

### 🔹 Flujo

```text
Request
  ↓
Check DB (IdempotencyKeys)
  ↓
[Existe] → return response
[No existe] → ejecutar → guardar resultado
```

---

### 🔹 Reglas

* TTL: opcional (puedes limpiar por job simple)
* Scope: `TenantId + Command + Key`

---

### 🔹 Resultado

✔ Consistencia garantizada
✔ 0 costo
❌ Más lento (aceptable)

---

## 6. Modelo de Errores (SE MANTIENE)

---

### 🔹 Formato

(SIN CAMBIO)

✔ RFC 7807
✔ `code` obligatorio
✔ `correlationId` obligatorio

---

### 🔹 Implementación

```text
Middleware global
```

👉 No necesitas infraestructura adicional

---

## 7. Semántica HTTP (Ajustada)

| Caso          | Código |
| ------------- | ------ |
| éxito command | 200    |
| éxito query   | 200    |
| validación    | 400    |
| no encontrado | 404    |
| conflicto     | 409    |
| no autorizado | 401    |
| forbidden     | 403    |
| error interno | 500    |

---

### 🔥 Cambio clave

❌ 202 eliminado
👉 No hay async distribuido real aún

---

## 8. Consistencia Observacional

---

### 🔹 Modelo real

```text
Command → DB → Outbox → Background → misma DB
```

---

### 🔹 Tipo

| Tipo  | Estado         |
| ----- | -------------- |
| Write | Strong         |
| Read  | Near-real-time |

---

### 🔹 SLA ajustado

| Tipo         | Latencia |
| ------------ | -------- |
| Command      | <250ms   |
| Proyecciones | 1–3s     |
| OEE          | 3–5s     |

---

## 9. Query Contract (SIMPLIFICADO)

---

### 🔵 `GetOrdersDashboard`

---

### 🔹 Endpoint

```http
GET /api/v1/orders/dashboard
```

---

### 🔹 Qué cambia

| Industrial         | Low Cost |
| ------------------ | -------- |
| Dapper obligatorio | ❌        |
| Read DB            | ❌        |
| EF prohibido       | ❌        |

---

### 🔹 Estrategia

```text
✔ EF Core (Select optimizado)
✔ SQL directo solo si es necesario
```

---

### 🔹 Regla

```text
Primero EF → optimizar después si duele
```

---

### 🔹 Respuesta

(SIN CAMBIO)

---

## 10. Seguridad (SE MANTIENE)

---

### 🔹 Reglas

✔ TenantId desde JWT
✔ Validación por endpoint
✔ Aislamiento multi-tenant

---

👉 Esto NO se toca

---

## 11. Observabilidad (SIMPLIFICADA)

---

### 🔹 Logs mínimos

```text
CorrelationId
CommandType
Latency
Result
```

---

### 🔹 Qué se elimina

❌ OpenTelemetry
❌ tracing distribuido

👉 Se deja preparado, no implementado

---

## 12. Anti-Patterns (SIGUEN IGUAL)

No cambian.
Esto es arquitectura, no infraestructura.

---

## 13. Enforcement Checklist (Ajustado)

* [ ] Commands con pre/post condiciones
* [ ] Idempotency en DB
* [ ] Endpoints versionados
* [ ] RFC 7807 implementado
* [ ] Queries con EF optimizado
* [ ] Sin infra externa
* [ ] Outbox activo

---

## 14. Principio Rector (Low Cost SDS)

> **“Formaliza el comportamiento, simplifica la ejecución.”**

---

## 15. Resultado Final

Con esta versión tienes:

✔ Contratos sólidos (igual que enterprise)
✔ Implementación simple (monolito real)
✔ 0 dependencias externas
✔ Consistencia garantizada
✔ Listo para escalar sin romper API