# 📑 07. Seguridad y Multitenancy (Low-Cost Edition)

---

## 1. Modelo de Multitenancy (Obligatorio desde día 1)

### 🔹 Qué

Aislamiento **lógico estricto por `TenantId`**, aplicado en:

* Write Model
* Queries
* Eventos
* Idempotencia

---

### 🔹 Regla fundamental

```text
Toda operación requiere TenantId (read/write/event)
```

---

### 🔹 Enforcement mínimo (suficiente en low cost)

#### 1. Base entity

```csharp
public abstract class TenantEntity
{
    public Guid TenantId { get; protected set; }
}
```

---

#### 2. Tenant Provider

```csharp
public interface ITenantProvider
{
    Guid TenantId { get; }
}
```

Fuente: JWT

---

#### 3. Global Query Filter (EF Core)

```csharp
modelBuilder.Entity<Order>()
    .HasQueryFilter(e => e.TenantId == _tenantProvider.TenantId);
```

---

### 🔹 Regla crítica

| Violación           | Impacto         |
| ------------------- | --------------- |
| Query sin TenantId  | Data leak       |
| Write sin TenantId  | Corrupción      |
| Evento sin TenantId | No trazabilidad |

---

## 2. Scope Operativo (Simplificado)

### 🔹 Low cost decision

```text
Tenant → Plant → Line (opcional en fase 1)
```

👉 Solo **TenantId obligatorio**
👉 `PlantId` y `LineId` pueden agregarse progresivamente

---

### 🔹 Evento mínimo requerido

```csharp
public abstract record IntegrationEvent
{
    public Guid EventId { get; init; }
    public DateTime OccurredAtUtc { get; init; }

    public Guid TenantId { get; init; }

    public Guid CorrelationId { get; init; }
}
```

👉 Se reduce payload sin perder trazabilidad base

---

## 3. Autenticación (Simplificada)

### 🔹 Estándar

* JWT (Bearer)
* Firma válida (issuer configurable)

---

### 🔹 Claims mínimas

| Claim     | Obligatorio |
| --------- | ----------- |
| sub       | ✅           |
| tenant_id | ✅           |

---

### 🔹 Regla

```text
Sin tenant_id → 401 Unauthorized
```

---

### 🔹 Low cost decision

❌ No OIDC complejo al inicio
✅ JWT simple (Auth0, Firebase Auth, o custom)

---

## 4. Autorización (Reducida pero correcta)

### 🔹 Modelo

```text
Policy-based simple
```

---

### 🔹 Ejemplo

```csharp
[Authorize(Policy = "CanStartOperation")]
```

---

### 🔹 Definición mínima

```csharp
options.AddPolicy("CanStartOperation",
    p => p.RequireClaim("permissions", "operation:start"));
```

---

### 🔹 Low cost decision

❌ No RBAC complejo
❌ No motor externo
✅ Policies simples en API

---

## 5. Aislamiento en Base de Datos (Fase 1)

### 🔹 Qué se mantiene

✅ Filtro por Tenant en aplicación
✅ Índices por Tenant

---

### 🔹 Qué se elimina temporalmente

❌ Row-Level Security (RLS)

---

### 🔹 Índice obligatorio

```sql
CREATE INDEX IX_Orders_Tenant
ON Orion.Orders (TenantId);
```

---

### 🔹 Justificación

RLS agrega:

* complejidad
* debugging difícil
* overhead

👉 Se introduce en fase 2+

---

## 6. Auditoría (Versión Low Cost)

### 🔹 Qué

Auditoría **mínima pero útil**

---

### 🔹 Estrategia

```text
Logs estructurados (NO tabla dedicada aún)
```

---

### 🔹 Log mínimo

```json
{
  "action": "StartOperation",
  "tenantId": "...",
  "userId": "...",
  "aggregateId": "...",
  "correlationId": "...",
  "timestamp": "..."
}
```

---

### 🔹 Low cost decision

❌ No tabla AuditLogs aún
❌ No pipeline asíncrono
✅ Logging estructurado (Serilog)

---

## 7. Seguridad en Transporte

### 🔹 Obligatorio

* HTTPS (TLS)
* Rechazar HTTP

---

### 🔹 Low cost

👉 Configuración del hosting (nginx / cloud)
👉 No necesitas setup complejo

---

## 8. Dispositivos / IIoT (POSTERGADO)

### 🔹 Fase 1

❌ No API Keys
❌ No rotación

---

### 🔹 Alternativa

👉 Todo entra vía API autenticada (JWT)

---

### 🔹 Fase futura

* API Keys por dispositivo
* Rotación
* Vault

---

## 9. Protección contra Replays (Idempotencia)

### 🔹 Qué

Protección contra duplicados

---

### 🔹 Implementación low cost

```text
SQL Table (NO Redis)
```

---

### 🔹 Esquema

```sql
IdempotencyKeys
---------------
Key
TenantId
Command
Response
CreatedAtUtc
```

---

### 🔹 Regla

```text
Si existe → devolver respuesta previa
```

---

## 10. Threat Model (Simplificado)

| Riesgo                | Mitigación     |
| --------------------- | -------------- |
| Data leak             | Tenant filter  |
| Replay                | Idempotencia   |
| Token inválido        | Validación JWT |
| Acceso indebido       | Policies       |
| Falta de trazabilidad | Logs           |

---

## 11. Observabilidad de Seguridad (Básica)

### 🔹 Logs clave

* Auth failures
* Forbidden access
* Commands ejecutados

---

### 🔹 Low cost

❌ No métricas avanzadas
❌ No alerting complejo
✅ Logs + correlationId

---

## 12. Enforcement Checklist (Low Cost)

* [ ] Todas las entidades tienen TenantId
* [ ] JWT incluye tenant_id
* [ ] Query Filter activo
* [ ] Policies básicas configuradas
* [ ] Idempotencia en SQL
* [ ] Logs con CorrelationId
* [ ] HTTPS obligatorio

---

## 13. Anti-Patterns Prohibidos (Siguen siendo críticos)

| Anti-pattern              | Impacto        |
| ------------------------- | -------------- |
| ignorar TenantId          | data leak      |
| lógica de auth en handler | inconsistencia |
| no validar JWT            | acceso total   |
| no usar idempotencia      | duplicación    |

---

## 14. Principio Rector (Low Cost)

> **“Primero aislamiento y trazabilidad, luego sofisticación.
> Si no puedes garantizar TenantId y consistencia, no tienes sistema.”**

---

## 15. Resultado

Esta versión te deja:

* ✔ Multi-tenant real desde día 1
* ✔ Seguridad suficiente para producción inicial
* ✔ Costo casi cero
* ✔ Base limpia para escalar

---

## 16. Segregación Contextual de Datos (RBAC + CBAC)

### 🔹 Definición
La seguridad en ORION no es solo binaria (Acceso/No Acceso), sino **Contextual**. Un usuario solo puede interactuar con los datos que pertenecen a su jerarquía operativa asignada.

### 🔹 Reglas de Oro por Rol

| Rol | Alcance de Datos (Data Scope) | Visibilidad de UI |
| :--- | :--- | :--- |
| **SystemAdmin** | Global (Todos los Tenants/Plantas) | Control total de configuración. |
| **PlantAdmin** | Limitado a su `PlantId` | Gestión de órdenes y usuarios de su planta. |
| **Operator** | Limitado a su `MachineId` asignado | Solo telemetría y ejecución de órdenes. |
| **Viewer** | Lectura según `PlantId` | Solo dashboards (Andon Boards). |

### 🔹 Enforcement
1. **Frontend**: Los servicios DEBEN anexar automáticamente los filtros `plantId` o `machineId` obtenidos del `UserContext`.
2. **Backend**: Los Handlers DEBEN validar que el `PlantId` solicitado coincida con el Claim del usuario (o ser SystemAdmin).
3. **UI**: El uso de la directiva `*appHasRole` es obligatorio para ocultar controles administrativos en terminales de planta.

---

## 17. Conclusión
Esta arquitectura garantiza un entorno **Zero Trust** entre plantas, donde un error de configuración en una línea no puede comprometer la visibilidad de otra planta del mismo Tenant.