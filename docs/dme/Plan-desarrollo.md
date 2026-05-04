# 📑 Execution Blueprint: ORION MES (Extended Low Cost)

Este documento es la especificación técnica definitiva para la ejecución del proyecto. Cada incremento es una unidad de entrega cerrada.

---

## 🧱 Incremento 00: Bootstrap Funcional (Infraestructura Base)
**Objetivo**: Sistema base ejecutable con estándares de comunicación y logging.
*   **Solution Setup**: Proyectos `Domain`, `Infrastructure`, `Api`, `Tests` (Cap 02).
*   **Result Pattern**: Implementar `Result<T>` en `Domain.Common`.
*   **MediatR**: Configurar Pipeline base y registro de Handlers.
*   **Observabilidad**: 
    *   Middleware de `CorrelationId` (inyectar en Header y LogContext).
    *   Serilog configurado con salida estructurada.
*   **Gobernanza**: `ArchitectureTests.cs` (NetArchTest) validando pureza del Dominio.

---

## 🔐 Incremento 01: Identidad y RBAC (Autenticación + Permisos)
**Objetivo**: Identidad operativa y control de acceso.
*   **Dominio**: Entidad `User` con `TenantId`, `Email` y `PasswordHash`.
*   **RBAC**: Modelo de Roles y Permisos granulares (ej. `orders:start`).
*   **Seguridad**: 
    *   BCrypt para hashing de passwords.
    *   JWT HS256 con claims: `tenant_id`, `permissions`, `sub`.
*   **Endpoints**: `POST /auth/login` y `POST /auth/register`.

---

## 🏢 Incremento 02: Tenancy + Seguridad Base
**Objetivo**: Aislamiento real de datos a nivel framework.
*   **Persistence**: `Global Query Filter` en EF Core filtrando por `TenantId`.
*   **Context**: `ITenantProvider` real extrayendo datos del JWT Claims.
*   **BaseEntity**: Propiedades de auditoría automática (`TenantId`, `CreatedAt`).

---

## 📦 Incremento 03: Catálogos Base (Data Maestra)
**Objetivo**: Establecer la data maestra del MES.
*   **Entidades**: `WorkCenters`, `Machines`, `Products`, `Operations`, `Shifts`.
*   **Reglas**: 
    *   Mecanismo de **Soft Delete** (`IsActive`).
    *   `IDataSeeder` para carga inicial por Tenant.
*   **VSA**: CRUDs básicos con filtrado multi-tenant obligatorio.

---

## ⚙️ Incremento 04: Configuración de Órdenes (Routing)
**Objetivo**: Definir el proceso de fabricación.
*   **Entidades**: `Process`, `ProcessStep`, `ProcessVersion`.
*   **Versioning**: Modelo "Append-only" (Inmutable) para trazabilidad histórica.
*   **Validación**: Validación de DAG (grafo acíclico dirigido) para la secuencia de pasos.

---

## 📑 Incremento 05: Creación de Órdenes (Core MES)
**Objetivo**: Inicio del flujo productivo.
*   **Comando**: `CreateOrderCommand`.
*   **Lógica**: Generación automática de `OrderOperations` basada en la ruta del proceso.
*   **Atomicidad**: Persistencia de Estado + Outbox Event `OrderCreated`.

---

## 🚀 Incremento 06: Ejecución de Orden (FSM)
**Objetivo**: Ejecución real industrial en planta.
*   **Operaciones**: `StartOperation`, `CompleteOperation`, `FailOperation`.
*   **Dominio**: 
    *   Máquina de Estados (FSM) protegida en el Agregado.
    *   **Asignación**: Registro obligatorio de `MachineId` y `UserId` en la ejecución.
*   **Eventos**: Emisión de eventos de ejecución para analítica.

---

## 💓 Incremento 07: Background Processing (Outbox Worker)
**Objetivo**: Sistema vivo y resiliente.
*   **Worker**: `OutboxProcessor` (BackgroundService) con polling de 1s.
*   **Resiliencia**: Lógica de **Retry** con contador y marca de `ProcessedDate`.
*   **Dispatch**: Publicación interna vía MediatR.

---

## 📊 Incremento 08: Proyecciones (Read Model)
**Objetivo**: Dashboards operativos rápidos.
*   **Read Models**: Tablas planas para Dashboard, Estado de Máquinas y Operaciones.
*   **Persistencia**: Uso de **SQL UPSERT** para garantizar consistencia eventual rápida.

---

## 📈 Incremento 09: OEE Básico
**Objetivo**: Generar valor industrial real.
*   **Math**: Motor de cálculo puro (A x P x Q).
*   **Snapshots**: Guardado de histórico de OEE por hora.

---

## 📡 Incremento 10: Eventos + Auditoría (Trazabilidad)
**Objetivo**: Compliance y auditoría total.
*   **AuditLog**: Registro de cambios granulares en entidades.
*   **Envelope**: `CorrelationId` + `CausationId` en todos los eventos.

---

## 🔐 Incremento 11: Hardening (Resiliencia Low-Cost)
**Objetivo**: Blindaje contra fallos de red y duplicados.
*   **Idempotencia**: Verificación de `clientKey` en tabla `IdempotencyKeys`.
*   **Timeouts**: Configuración de límites de tiempo en DB y API.
*   **Polly**: Reintentos simples en la capa de persistencia.

---

## 📊 Incremento 12: Observabilidad Operativa
**Objetivo**: Trazabilidad completa en producción.
*   **Logging**: Serilog enriquecido con contexto de Negocio (Order, Tenant, Machine).

---

## 🔔 Incremento 13: Servicio de Notificaciones (Alertas)
**Objetivo**: Notificación de GAPs y fallos al usuario.
*   **Alertas**: Handler que genera notificaciones tras eventos críticos.
*   **Smart Polling**: Frontend consultando notificaciones no leídas.
