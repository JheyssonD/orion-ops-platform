# 📑 01. Visión y Filosofía del Proyecto ORION

## 1. Visión del Sistema
El proyecto **ORION** es un sistema de observabilidad industrial de alta disponibilidad diseñado para integrarse sobre procesos de manufactura existentes.

*   **🔹 El Qué**: Una capa de inteligencia operativa que se posiciona sobre procesos industriales existentes (tipo MES).
*   **🔹 El Por Qué**: La industria suele tener "datos muertos" (logs y registros que no se analizan), lo que impide la mejora continua.
*   **🔹 El Para Qué**: Reducir el desfase temporal entre la ocurrencia de una desviación operativa (GAP) y su resolución, optimizando así el OEE (Efectividad General de los Equipos).
*   **🔹 El Cómo**: Mediante el uso de tecnologías modernas, reactivas y una arquitectura de alto rendimiento: Backend en .NET 10 con Minimal APIs y SignalR, Frontend en Angular 22 con Signals, SQL Server + Redis para persistencia, y procesamiento asíncrono mediante Workers.

---

## 2. Principios Fundamentales (Reglas de Diseño)

### 🔹 Determinismo del Sistema
*   **Qué**: El sistema debe producir siempre el mismo resultado ante los mismos inputs.
*   **Por Qué**: Evita la aparición de estados inconsistentes o "fantasmas" lógicos en producción.
*   **Para Qué**: Garantizar la confiabilidad operativa y la capacidad de auditoría total.
*   **Cómo**: Uso estricto de invariantes en el Aggregate Root e idempotencia en todos los comandos.
*   **Restricción**: Se prohíbe lógica no determinista (dependencia de `DateTime.Now` sin inyección, servicios externos sin control de idempotencia o efectos secundarios fuera de la transacción del Aggregate).

### 🔹 Fuente Única de Verdad (Single Source of Truth)
*   **Qué**: El estado válido vive exclusivamente dentro del dominio (**Order Aggregate**).
*   **Por Qué**: Evita divergencias críticas entre la base de datos, el caché de Redis y la interfaz de usuario.
*   **Para Qué**: Asegurar la consistencia total del sistema en entornos concurrentes.
*   **Cómo**: Toda mutación pasa obligatoriamente por el Aggregate Root; prohibido actualizar la DB directamente desde handlers externos o queries (Dapper).

### 🔹 Límite del Aggregate Root (Order)
*   **Qué**: El Aggregate Root `Order` actúa como la frontera única de consistencia transaccional.
*   **Por Qué**: Asegurar que las reglas de negocio y las invariantes se apliquen de forma atómica sobre la unidad de trabajo completa.
*   **Para Qué**: Evitar estados parciales o inconsistencias lógicas entre la orden y sus operaciones.
*   **Cómo**: 
    - **Incluye**: Entidad `Order`, colección de `OrderOperations`, estados de ejecución y validaciones de dependencias (DAG).
    - **Excluye**: GAPs (gestionados externamente), AuditLog (infraestructura) y proyecciones de lectura (Read Models).
    - **Regla de Ciclo de Vida**: El GAP **NO** forma parte del Aggregate Order ni de su transacción. Su consistencia y ciclo de vida son independientes para garantizar escalabilidad y evitar bloqueos en el núcleo de la orden. Ninguna entidad fuera del Aggregate puede modificar su estado interno directamente.

### 🔹 Separación CQRS (Command vs Query)
*   **Qué**: Separación estricta entre las operaciones de escritura y lectura.
*   **Por Qué**: Optimiza el rendimiento al no sobrecargar el modelo de dominio con necesidades de visualización complejas.
*   **Para Qué**: Soportar dashboards masivos en tiempo real sin afectar la integridad de las transacciones.
*   **Cómo**: Commands vía **EF Core** (transaccional) y Queries vía **Dapper** (exclusivamente Read-Only). **Las queries nunca pueden modificar estado**.

### 🔹 Arquitectura Event-Driven Interna
*   **Qué**: El sistema se basa en eventos de dominio para desacoplar módulos internos.
*   **Por Qué**: Reducir el acoplamiento entre features y permitir que el sistema reaccione de forma asíncrona a cambios de estado.
*   **Para Qué**: Facilitar la escalabilidad modular y el procesamiento de efectos secundarios (métricas, notificaciones) sin bloquear el flujo principal.
*   **Cómo**: Emisión de eventos inmutables desde el Aggregate y consumo mediante Workers y proyecciones de lectura.

---

## 3. Convenciones de Ingeniería (KISS, SOLID, Clean Code)

### 🔹 Atomicidad
*   **Qué**: Operaciones de dominio totalmente atómicas y transaccionales.
*   **Por Qué**: Los procesos industriales no admiten estados parciales.
*   **Para Qué**: Garantizar la consistencia absoluta de los datos ante fallos.
*   **Cómo**: Implementación de transacciones ACID gestionadas por el Unit of Work de EF Core.

### 🔹 Validación
*   **Qué**: Validación exhaustiva de datos antes de que alcancen el dominio.
*   **Por Qué**: Mantener el núcleo del negocio limpio de datos malformados.
*   **Para Qué**: Proporcionar feedback inmediato al operario y proteger las reglas de negocio.
*   **Cómo**: Uso sistemático de **FluentValidation** en el pipeline de MediatR.

### 🔹 Eficiencia DDL
*   **Qué**: Manejo optimizado y seguro de cambios en el esquema de la base de datos.
*   **Por Qué**: La producción 24/7 no permite bloqueos de tablas prolongados.
*   **Para Qué**: Evolucionar el esquema de datos sin interrumpir la operación de planta.
*   **Cómo**: Uso de scripts versionados, cambios backward-compatible y ejecución mediante tablas temporales para procesar cambios masivos en lotes.

### 🔹 UI/UX Industrial
*   **Qué**: Interfaz de usuario optimizada específicamente para entornos de planta.
*   **Por Qué**: El operario requiere información clara, de alto contraste y mínima fricción.
*   **Para Qué**: Reducir el tiempo de respuesta humano y evitar errores de captura.
*   **Cómo**: Implementación obligatoria de **Dark Mode**, feedback instantáneo mediante **SignalR** y diseño basado en **Tailwind CSS**.

---

## 4. Definiciones de Entidades y Comportamiento Crítico

### 🔹 Definición de GAP
*   **Qué**: Representa una desviación operativa detectada durante la ejecución.
*   **Por Qué**: Permite capturar interrupciones o fallos de máquina en tiempo real.
*   **Para Qué**: Alimentar métricas de OEE y análisis de causa raíz.
*   **Cómo**: 
    - Se crea mediante el comando `ReportGap` asociado a una `Operation`.
    - **Estados**: `Active`, `Resolved`.
    - **Invariante Crítica**: No pueden existir dos GAPs activos simultáneamente para la misma operación. Garantizado por validación en Application Layer e índices únicos en DB (`OperationId` donde `IsActive = 1`).

### 🔹 Definición de Comando Crítico
*   **Qué**: Todo comando que modifica el estado del dominio o afecta directamente las métricas operativas.
*   **Incluye**: `StartOperation`, `CompleteOperation`, `FailOperation`, `ReportGap`, `RepairOperation`, `ReleaseOrder`.
*   **Excluye**: Queries y operaciones de solo lectura.
*   **Para Qué**: Asegurar que las acciones vitales de planta sean 100% transaccionales e idempotentes.
*   **Cómo**: Marcado mediante la interfaz `ICriticalCommand` y procesado por un Middleware que valida la `IdempotencyKey`.

---

## 5. Reglas Operativas Globales (Contratos Técnicos)

### 🔹 Regla de Auditoría Total
*   **Qué**: Todo cambio relevante en el estado debe registrarse de forma inmutable.
*   **Por Qué**: La trazabilidad industrial es un requisito legal y operativo.
*   **Para Qué**: Permitir análisis forense de datos y reconstrucción de eventos ante fallos.
*   **Cómo**: **Registro obligatorio en un `AuditLog` dentro de la misma transacción del cambio de estado**. No se permite persistencia eventual para auditoría.

### 🔹 No Confianza en el Cliente
*   **Qué**: El backend nunca confía en los datos de contexto enviados por el frontend.
*   **Por Qué**: Prevención de ataques de inyección y manipulación de estado.
*   **Cómo**: El `tenantId` se resuelve exclusivamente desde el **JWT**, y toda validación de permisos se duplica en el servidor.

### 🔹 Regla de Idempotencia y Expiración
*   **Qué**: Todo comando crítico debe ser estrictamente idempotente.
*   **Por Qué**: Las redes inalámbricas industriales son inestables y provocan reintentos automáticos.
*   **Para Qué**: Evitar duplicaciones accidentales de operaciones críticas.
*   **Cómo**: Uso obligatorio de una `IdempotencyKey` única por `TenantId + CommandType + ClientKey`. Registro en la tabla `ProcessedCommands` con un **TTL de 24 horas**.
*   **Restricción**: El sistema **NO** garantiza idempotencia fuera de la ventana de tiempo del TTL. Es responsabilidad del cliente gestionar reintentos fuera de este rango.

### 🔹 Fuente de Tiempo y Reloj del Sistema
*   **Qué**: El sistema utiliza una única fuente de tiempo centralizada y estandarizada.
*   **Por Qué**: Evitar inconsistencias en cálculos de OEE y registros de auditoría entre servidores.
*   **Cómo**: Uso obligatorio de `DateTime.UtcNow` abstraído mediante una interfaz `IClock` o `TimeProvider`. Prohibido el uso de tiempo del cliente.

### 🔹 Concurrencia Optimista
*   **Qué**: Control de concurrencia basado en versiones de fila (`RowVersion`).
*   **Por Qué**: Evita bloqueos pesados garantizando que no se sobrescriban cambios simultáneos.
*   **Cómo**: Uso de la propiedad `RowVersion` en EF Core y manejo de `DbUpdateConcurrencyException` para retornar un error **409 Conflict** con el estado actual del registro.

---

## 6. Arquitectura de Eventos y Resiliencia

### 🔹 Contrato de Evento de Dominio
*   **Qué**: Estructura estándar e inmutable para todos los eventos generados en el dominio.
*   **Por Qué**: Garantizar consistencia, trazabilidad y compatibilidad entre módulos.
*   **Cómo**: Estructura: `eventId`, `eventType`, `eventVersion`, `occurredOnUtc`, `aggregateId`, `sequenceNumber`, `correlationId`, `payload`.
*   **Garantías**:
    - **Determinismo**: El `sequenceNumber` es incrementado por el Aggregate dentro de la transacción antes del commit.
    - **Persistencia**: El Outbox se persiste en la misma transacción que el Aggregate para garantizar consistencia atómica.
    - **Publicación**: Los eventos **nunca** se publican dentro de la transacción del dominio; solo post-commit vía el proceso de Relay del Outbox.
    - **Entrega**: Garantía **At-least-once**. **Todos los consumidores de eventos deben ser idempotentes** para soportar reentregas.
    - **Escalabilidad**: Los eventos deben ser particionados por `aggregateId` para garantizar orden y escalabilidad horizontal.
    - **Orden de Eventos**: Los consumidores deben validar el `sequenceNumber` y rechazar o posponer eventos que lleguen fuera del orden lógico esperado.

### 🔹 Manejo de Fallos en Procesamiento Asíncrono
*   **Qué**: Estrategia de resiliencia para Workers y consumidores de eventos.
*   **Por Qué**: Los sistemas distribuidos fallan parcialmente.
*   **Cómo**: Retries con **backoff exponencial**, uso de **Dead Letter Queue (DLQ)** tras agotar reintentos, y monitoreo mediante dashboard de observabilidad para re-procesamiento.

---

## 7. Responsabilidad del Frontend (Contrato UI)

### 🔹 Qué
El frontend es un consumidor pasivo del estado del backend.

### 🔹 Por Qué
Evitar lógica de negocio duplicada o inconsistente en el cliente.

### 🔹 Cómo
*   El frontend **NO** calcula estados ni decide transiciones; **SOLO** renderiza el estado recibido.
*   **Sincronización**: Uso de **SignalR** para actualizaciones en tiempo real y estado reactivo basado en **Angular Signals**. Como medida de resiliencia senior, se implementará un **Polling Fallback** automático en caso de pérdida de conexión del WebSocket.

---

## 8. Contrato de Error Estándar

### 🔹 Qué
Todos los errores y fallos de validación deben seguir una estructura de respuesta uniforme.

### 🔹 Regla de Oro: Errores Nunca Silenciosos
*   **Qué**: El sistema nunca falla de forma silenciosa. Toda excepción debe traducirse a un error explícito.
*   **Por Qué**: Facilitar el debugging en planta y la trazabilidad operativa.
*   **Cómo**: Toda excepción debe retornar un error con un `correlationId` único. Estructura obligatoria:
```json
{
  "code": "OPERATION_ALREADY_STARTED",
  "message": "La operación ya fue iniciada por otro usuario",
  "details": {},
  "correlationId": "guid-de-trazabilidad"
}
```
- **Reglas Críticas**: El campo `code` es la única fuente de verdad para la lógica en frontend. El `message` es informativo y nunca debe usarse para lógica de negocio.

---

## 9. Requisitos No Funcionales (SLO)

### 🔹 Disponibilidad y Latencia
*   **Disponibilidad**: 99.9% de uptime mensual.
*   **Latencia API**: < 200ms para comandos críticos.
*   **Tiempo Real**: Eventos propagados en < 1s desde su ocurrencia física.

### 🔹 Regla de Incumplimiento de SLO
*   **Qué**: Protocolo automático ante violación de SLO críticos.
*   **Cómo**: La violación de un SLO debe generar:
    - Alerta automática en sistema de monitoreo.
    - Registro detallado en el sistema de observabilidad.
    - **Activación obligatoria de un proceso de revisión post-mortem**.

### 🔹 Consistencia
*   **Escritura (Dominio)**: Se prioriza **Consistencia Fuerte sobre Disponibilidad**.
*   **Lectura (Dashboards)**: Se prioriza **Disponibilidad sobre Consistencia (Consistencia Eventual)**. Las proyecciones pueden estar temporalmente desfasadas respecto al dominio.

---

## 10. Definición de Éxito y Fallo del Sistema

### 🔹 Definición de Éxito
*   No existen estados inválidos en las órdenes de producción.
*   No existen GAPs duplicados en una misma operación.
*   El cálculo del OEE es reproducible y determinístico.
*   Aislamiento total de datos entre Tenants.
*   Todos los comandos críticos son procesados de forma idempotente.

### 🔹 Definición de Fallo y Severidad
*   **Fallo**: Violación de invariantes, duplicidad de GAPs activos, ejecución sin idempotencia o fuga de datos.
*   **Severidad**: 
    - **Crítico**: Rompe invariantes de negocio o seguridad (Intervención inmediata).
    - **Alto**: Afecta la operación pero no rompe la consistencia estructural.
    - **Medio**: Degradación de performance o latencia.
    - **Bajo**: Issues estéticos o no bloqueantes.

---

## 11. Clasificación y Versionado del Sistema
*   **Clasificación**: ORION es un **Sistema Crítico de Negocio (Business-Critical System)**.
*   **Versionado**: APIs versionadas por ruta (`/api/v1/...`) y eventos con `eventVersion` para asegurar compatibilidad hacia atrás.