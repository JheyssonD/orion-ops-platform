# 📑 Execution Blueprint: ORION MES (Extended Low Cost)

Este documento es la especificación técnica definitiva para la ejecución del proyecto. Cada incremento es una unidad de entrega cerrada.

---

## 🧱 Incremento 00: Bootstrap Funcional (Infraestructura Base)
**Objetivo**: Establecer los cimientos transversales del sistema.

### 🔹 Detalles Técnicos:
*   **Solution Setup**: Consolidación de `services/` en `Orion.sln` con proyectos `Domain`, `Infrastructure`, `Api`, `Tests`.
*   **Result Pattern**: Implementar `Orion.Domain.Common.Result<T>` para evitar el uso de excepciones en el flujo normal.
*   **Observabilidad**: 
    *   Middleware en `Api` para inyectar `X-Correlation-Id`.
    *   Configuración de Serilog con `LogContext.PushProperty("CorrelationId", ...)`.
*   **Gobernanza**: `ArchitectureTests.cs` usando `NetArchTest` para validar las fronteras del DME.

**Validación**: `GET /health` devuelve un JSON con `Status: Healthy` y el header `X-Correlation-Id`.

---

## 🔐 Incremento 01: Autenticación + Usuarios (Identidad)
**Objetivo**: Identidad multi-tenant funcional.

### 🔹 Detalles Técnicos:
*   **Dominio**: Entidad `User` con `PasswordHash`, `Email` y `TenantId` (vinculante).
*   **Seguridad**: 
    *   `IdentityService` en `Infrastructure` usando BCrypt.Net.
    *   Generador JWT con claims: `sub`, `email`, `tenant_id`, `role`.
*   **Endpoints**: `POST /auth/login` y `POST /auth/register`.

**Validación**: Test que registra un usuario y verifica que el JWT retornado contiene el `tenant_id` correcto.

---

## 🏢 Incremento 02: Tenancy + Seguridad Base
**Objetivo**: Aislamiento forzado por diseño.

### 🔹 Detalles Técnicos:
*   **Infrastructure**: 
    *   `ITenantProvider` inyectado en el `DbContext`.
    *   `OnModelCreating` configura `HasQueryFilter` automáticamente para toda entidad que herede de `BaseEntity`.
*   **BaseEntity**: Propiedades `TenantId`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`.

**Validación**: Crear datos con Tenant A, autenticar como Tenant B, y verificar que `dbContext.Set<T>().ToList()` devuelve cero registros.

---

## 📦 Incremento 03: Catálogos Base (Data Maestra)
**Objetivo**: Entidades de configuración para el MES.

### 🔹 Detalles Técnicos:
*   **Features (VSA)**: Implementar Slices para `WorkCenters`, `Machines`, `Products`, `Operations`.
*   **Seed**: Mecanismo de `IDataSeeder` para poblar datos maestros iniciales por tenant.

**Validación**: CRUD completo funcional para `Machines` validando que no se pueden crear máquinas sin un `WorkCenter` asociado.

---

## ⚙️ Incremento 04: Configuración de Órdenes (Routing)
**Objetivo**: El "Cómo" de la fabricación.

### 🔹 Detalles Técnicos:
*   **Dominio**: 
    *   `Process`: Agregado raíz.
    *   `ProcessVersion`: Versionado semántico. Al cambiar el routing, se crea una nueva versión (Inmutable).
    *   `ProcessStep`: Value Object que define secuencia y tiempos estándar.

**Validación**: Crear un proceso con 3 pasos y verificar que el sistema valida la secuencia correlativa.

---

## 📑 Incremento 05: Creación de Órdenes (Core MES)
**Objetivo**: Lanzamiento de producción.

### 🔹 Detalles Técnicos:
*   **Comando**: `CreateOrderCommand` (Api Feature).
*   **Lógica**: 
    *   Carga del `ProcessVersion` activo.
    *   Generación de lista de `OrderOperations`.
    *   Inserción atómica (Order + Outbox Event `OrderCreated`).

**Validación**: Verificar que tras crear la orden, la tabla `OrderOperations` tiene el número correcto de pasos.

---

## 🚀 Incremento 06: Ejecución de Orden (FSM)
**Objetivo**: Registro de piso de planta.

### 🔹 Detalles Técnicos:
*   **Aggregate Root `Order`**:
    *   Método `StartOperation(operationId)` con guardias: ¿La anterior terminó? ¿Ya está iniciada?
    *   Método `CompleteOperation(operationId, goodQty, scrapQty)`.
*   **Events**: `OperationStarted`, `OperationCompleted`.

**Validación**: Intentar iniciar la Operación 2 sin terminar la 1 y verificar que el dominio arroja un `Result.Failure`.

---

## 💓 Incremento 07: Background Processing (Outbox)
**Objetivo**: Desacoplamiento confiable.

### 🔹 Detalles Técnicos:
*   **Worker**: `OutboxProcessor` usando `BackgroundService`.
*   **Transacción**: `SELECT FOR UPDATE` (o equivalente SQL) para evitar race conditions en el worker.
*   **Dispatcher**: Invocar `IMediator.Publish(event)` para cada evento del Outbox.

**Validación**: Simular caída del worker, crear eventos, reiniciar worker y verificar procesamiento automático.

---

## 📊 Incremento 08: Proyecciones (Read Model)
**Objetivo**: Dashboards de alta performance.

### 🔹 Detalles Técnicos:
*   **Proyecciones**: Handlers que escuchan `OrderCreated`, `OperationStarted` y actualizan tablas planas `OrdersDashboard` y `EquipmentStatus`.
*   **SQL**: Uso de UPSERTs para mantener las proyecciones actualizadas.

**Validación**: Comparar el estado del Aggregate en el Write Model con el registro en la tabla de Proyección.

---

## 📈 Incremento 09: OEE Básico
**Objetivo**: Analítica industrial (Cap 06).

### 🔹 Detalles Técnicos:
*   **OeeCalculator**: Servicio de dominio que calcula `Disponibilidad = TiempoProd / TiempoTotal`.
*   **Bucketing**: Handler que actualiza la tabla `OeeSnapshots` cada vez que una operación cambia de estado.

**Validación**: Ejecutar un ciclo completo de una orden y verificar que el % de OEE calculado coincide con el modelo matemático.

---

## 📡 Incremento 10: Auditoría y Trazabilidad
**Objetivo**: Compliance total.

### 🔹 Detalles Técnicos:
*   **AuditLog**: Interceptor de EF Core que guarda cambios granulares (OldValue, NewValue) por campo.
*   **Event Envelope**: Incluir `CausationId` (ID del comando) en cada evento.

**Validación**: Consultar el rastro de una orden y reconstruir quién la inició y cuándo.

---

## 🔐 Incremento 11: Hardening (Resiliencia)
**Objetivo**: Blindaje contra el caos.

### 🔹 Detalles Técnicos:
*   **Idempotencia**: Middleware que verifica la tabla `IdempotencyKeys` usando el `clientKey`.
*   **Polly**: Implementar políticas de reintento simple para la base de datos.

**Validación**: Enviar el mismo comando de "Start Order" dos veces y verificar que el segundo retorna el mismo `Result` sin duplicar la orden.

---

## 📊 Incremento 12: Observabilidad Operativa
**Objetivo**: Telemetría de producción.

### 🔹 Detalles Técnicos:
*   **Logs**: Enriquecimiento con `MachineId` y `OperationId`.
*   **Métricas**: Contadores simples de órdenes completadas / fallidas expuestos vía logs estructurados.

**Validación**: Localizar en los logs el flujo completo de una orden específica usando su `CorrelationId`.
