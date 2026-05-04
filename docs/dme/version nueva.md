# 📑 02. Arquitectura de Software y Estructura de Directorios (Industrial-Grade)

## 1. Patrón Arquitectónico: Modular Monolith + VSA + CQRS
*   **🔹 Qué**: Un Monolito Modular organizado por **Vertical Slices** con separación física absoluta de modelos de lectura y escritura (**CQRS**).
*   **🔹 Por Qué**: Las arquitecturas de capas tradicionales dispersan la lógica de una funcionalidad en múltiples archivos distantes, facilitando el acoplamiento accidental. El CQRS físico evita que las necesidades de visualización (lectura) contaminen las reglas de integridad y consistencia (escritura).
*   **🔹 Para Qué**: Maximizar la cohesión operativa, permitir que cada funcionalidad evolucione independientemente y garantizar que el sistema pueda extraerse a microservicios en el futuro sin reingeniería.
*   **🔹 Cómo**: Implementando cada caso de uso como una "rebanada" vertical autónoma que contiene su propio flujo *end-to-end* (Endpoint → Handler → Dominio → Persistencia).
*   **🔹 Consistencia**: El sistema garantiza **consistencia fuerte** en el Write Model (transacciones ACID) y **consistencia eventual** en el Read Model (proyecciones asíncronas vía eventos).

---

## 2. Estructura Maestro de Directorios (Detalle Total)
*   **🔹 Qué**: Una jerarquía de archivos endurecida donde la ubicación del código dicta su función y sus restricciones.
*   **🔹 Por Qué**: El orden físico debe ser el primer mecanismo de defensa contra la erosión del sistema y el desorden arquitectónico.
*   **🔹 Para Qué**: Para que cualquier desarrollador identifique instantáneamente los límites de cada módulo, la dirección de las dependencias y los contratos de persistencia.
*   **🔹 Cómo**:

```text
orion-ops-platform/
│
├── services/                          # Backend (Source of Truth)
│   │
│   ├── api/                           # Core API (Modular Monolith)
│   │   ├── Orion.Api/                 # Host & Features (Vertical Slices)
│   │   │   ├── Features/
│   │   │   │   ├── Commands/          # 🔴 WRITE MODEL (Domain Mutators)
│   │   │   │   │   ├── Orders/
│   │   │   │   │   │   ├── StartOperation/
│   │   │   │   │   │   │   ├── Command.cs   # DTO Inmutable
│   │   │   │   │   │   │   ├── Handler.cs   # Orquestador Transaccional
│   │   │   │   │   │   │   ├── Validator.cs # FluentValidation Sintáctico
│   │   │   │   │   │   │   ├── Endpoint.cs  # Definición Minimal API
│   │   │   │   │   │   │   └── Mapping.cs   # Conversión DTO <-> Domain
│   │   │   │   │   │   ├── CompleteOperation/
│   │   │   │   │   │   └── ...
│   │   │   │   │   ├── Gaps/
│   │   │   │   │   └── WorkCenters/
│   │   │   │   │
│   │   │   │   ├── Queries/           # 🔵 READ MODEL (Projections)
│   │   │   │   │   ├── OrdersDashboard/
│   │   │   │   │   │   ├── Query.cs       # Criterios de filtrado
│   │   │   │   │   │   ├── Handler.cs     # Executor via Dapper
│   │   │   │   │   │   ├── Response.cs    # DTO Plano optimizado
│   │   │   │   │   │   └── Endpoint.cs    # GET Minimal API
│   │   │   │   │   ├── HourlyProductionDashboard/
│   │   │   │   │   ├── OeeDashboard/
│   │   │   │   │   └── GapMonitoringDashboard/
│   │   │   │   │
│   │   │   │   └── Shared/            # ⚠️ SOLO Middleware y Behaviors.
│   │   │   │       │                  # Prohibida lógica de dominio.
│   │   │   │       ├── Middleware/    # Auth, TenantFilter, GlobalErrors
│   │   │   │       ├── Idempotency/   # Interceptores de Command
│   │   │   │       └── Behaviors/     # Logging, Validation & Tx Pipelines
│   │   │
│   │   ├── Orion.Domain/              # DDD (Aggregates & Invariants)
│   │   │   ├── Aggregates/            # Order, Process, WorkCenter
│   │   │   ├── Entities/              # OrderOperation, Gap, AuditLog
│   │   │   ├── ValueObjects/          # OeeValue, Performance, Clock
│   │   │   ├── Events/                # Domain Events (Internos)
│   │   │   └── Rules/                 # Business Rules Engine
│   │   │
│   │   ├── Orion.Infrastructure/      # Implementaciones Técnicas
│   │   │   ├── Persistence/
│   │   │   │   ├── Write/             # EF Core (Transactional)
│   │   │   │   │   ├── EF/            # DBContexts & Mappings
│   │   │   │   │   └── Migrations/
│   │   │   │   └── Read/              # Dapper & ReadModels
│   │   │   │       ├── Dapper/        # Scripts SQL optimizados
│   │   │   │       └── ReadModels/    # TABLAS MATERIALIZADAS
│   │   │   ├── Messaging/
│   │   │   │   ├── Outbox/            # Outbox Message Relay
│   │   │   │   └── Integration/       # Integration Event Contracts
│   │   │   ├── Redis/                 # Cache & Deduplication Store
│   │   │   ├── Logging/               # Serilog Structured Logging
│   │   │   └── Observability/         # OpenTelemetry & Metrics
│   │   │
│   │   └── Orion.Tests/               # Cobertura > 90%
│   │       ├── Unit/                  # Business Logic Tests
│   │       ├── Integration/           # Database & Pipeline Tests
│   │       └── Architecture/          # NetArchTest (Enforce Rules)
│   │
│   ├── jobs/                          # Background Workers
│   │   └── Orion.Jobs/
│   │       ├── GapDetector/           # Monitoreo reactivo de retrasos
│   │       ├── OeeCalculator/         # Procesamiento pesado de eficiencia
│   │       ├── SyncJobs/              # Sincronización con ERP/Sistemas
│   │       └── Projections/           # Construcción de ReadModels (Dashboards)
│   │
│   ├── realtime/                      # SignalR Hubs (UI Reactiva)
│   ├── gateway/                       # BFF / Seguridad Edge
│   └── shared/                        # Kernel compartido entre componentes
│
└── ui/                                # Frontend (Angular 22 + Signals)
    └── orion-ui/
        ├── features/
        │   ├── orders/                # Escritura (Consume Commands API)
        │   ├── orders-dashboard/      # Lectura (Consume Queries API)
        │   ├── hourly-production/     # Lectura (Consume Queries API)
        │   ├── oee-dashboard/         # Lectura (Consume Queries API)
        │   └── gap-dashboard/         # Lectura (Consume Queries API)
        │   └── ...
```

---

## 3. Arquitectura de Eventos y Mensajería Industrial

### 3.1 Separación de Eventos (Domain vs Integration)
*   **🔹 Qué**: Distinción formal entre **Domain Events** (internos al Aggregate) e **Integration Events** (contratos externos).
*   **🔹 Por Qué**: Exponer el modelo interno del dominio al bus de mensajes genera un acoplamiento rígido que impide refactorizar el núcleo sin romper a los consumidores externos.
*   **🔹 Para Qué**: Mantener la integridad del lenguaje ubicuo y permitir versiones de contrato distintas para el exterior, facilitando la evolución del sistema.
*   **🔹 Cómo**: El Agregado emite eventos de dominio; la infraestructura (Outbox) los captura y los transforma en un **Event Envelope** estándar antes de su publicación.

### 3.2 Contrato Base de Mensajería (Event Envelope)
*   **🔹 Qué**: Un sobre de metadatos obligatorio para todo Integration Event.
*   **🔹 Por Qué**: Sin un contexto estandarizado, los eventos se vuelven "huérfanos", imposibilitando el rastreo industrial y el aislamiento multi-tenant.
*   **🔹 Para Qué**: Garantizar la trazabilidad total mediante `CorrelationId` y asegurar el aislamiento mediante `TenantId`, `PlantId` y `LineId`.
*   **🔹 Cómo**: Todo evento debe heredar de una estructura base: `EventId`, `EventType`, `EventVersion`, `OccurredAtUtc`, `TenantId`, `PlantId`, `LineId`, `CorrelationId`, `Source`.

### 3.3 Flujo Operativo de Eventos (End-to-End)
Para garantizar la integridad total, se define la secuencia única de ejecución:
*   **🔹 Qué**: Secuencia determinística de ejecución desde el comando hasta el consumo asíncrono.
*   **🔹 Por Qué**: La falta de un flujo estandarizado genera inconsistencias en la persistencia y pérdida de mensajes.
*   **🔹 Para Qué**: Asegurar que toda mutación sea atómica, trazable e irreversiblemente notificada.
*   **🔹 Cómo**:
    1.  **Command**: Emisión al `Handler`.
    2.  **Domain Execution**: El `Aggregate Root` genera un `Domain Event`.
    3.  **Atomic Transaction**: Commit de estado y `Outbox` en la misma transacción.
    4.  **Relay**: El `Outbox Dispatcher` publica en el `Broker`.
    5.  **Consumption**: Suscriptores procesan el evento asíncronamente.

### 3.4 Política de Versionado Industrial de Eventos
*   **🔹 Qué**: Reglas de evolución inmutable para contratos de mensajería.
*   **🔹 Por Qué**: Cambiar eventos existentes rompe los procesos históricos y de *replay*.
*   **🔹 Para Qué**: Permitir la evolución del sistema sin afectar la compatibilidad con consumidores antiguos o históricos.
*   **🔹 Cómo**:
    *   **Inmutabilidad**: Eventos existentes no se modifican.
    *   **Versionado**: Nuevos requerimientos generan una nueva versión (ej: `MachineStarted.v2`).
    *   **Compatibilidad**: Los consumidores soportan múltiples versiones durante la migración.

### 3.5 Event Partitioning Strategy (Orden Garantizado)
*   **🔹 Qué**: Estrategia de distribución física de mensajes en el Broker.
*   **🔹 Por Qué**: El procesamiento aleatorio rompe la cronología necesaria para cálculos de OEE y estados de máquina.
*   **🔹 Para Qué**: Garantizar el orden total de eventos pertenecientes a una misma entidad de negocio.
*   **🔹 Cómo**:
    *   **Partition Key**: `AggregateId` (Primary). Fallback: `WorkCenterId` / `LineId`.
    *   **Garantía**: Orden total por Agregado. Todos los eventos del mismo Agregado se dirigen a la misma partición física.
    *   **Regla**: Prohibido el round-robin aleatorio para eventos de dominio; el determinismo en el cálculo de OEE depende del orden cronológico por entidad.

### 3.6 Event Replay Strategy (Recuperación y Auditoría)
*   **🔹 Qué**: Capacidad de re-procesar streams de eventos históricos.
*   **🔹 Por Qué**: Errores en la lógica de proyecciones o migraciones de base de datos requieren reconstruir el estado.
*   **🔹 Para Qué**: Asegurar la auditabilidad total y la capacidad de corrección sin pérdida de información.
*   **🔹 Cómo**: Utilizando el Outbox histórico como fuente determinística para re-alimentar los consumidores de ReadModels.

---

## 4. Infraestructura, Resiliencia y Persistencia

### 4.1 Resiliencia del Outbox Dispatcher
*   **🔹 Qué**: Sistema de entrega garantizada de mensajes post-commit.
*   **🔹 Por Qué**: Los fallos en el Broker no deben invalidar la transacción de negocio ni perder el evento.
*   **🔹 Para Qué**: Mantener la consistencia eventual entre el Write Model y el Read Model bajo cualquier escenario de fallo de red.
*   **🔹 Cómo**: Aplicando **Backoff Exponencial** y moviendo fallos persistentes a una **Dead Letter Table (Poison Queue)** tras 5 intentos.

### 4.2 Idempotencia en el Consumo de Eventos
*   **🔹 Qué**: Mecanismo de deduplicación de procesamiento en los suscriptores.
*   **🔹 Por Qué**: La entrega *at-least-once* del Broker puede enviar el mismo mensaje múltiples veces.
*   **🔹 Para Qué**: Evitar la corrupción de ReadModels y cálculos duplicados de OEE/Gaps.
*   **🔹 Cómo**: Validando el `EventId` contra un **Deduplication Store** (Redis/DB) antes de la ejecución.

### 4.3 Definición de Transaction Boundaries (UoW)
*   **🔹 Qué**: Límites atómicos de ejecución para mutaciones de datos.
*   **🔹 Por Qué**: Transacciones mal definidas causan estados parciales inconsistentes.
*   **🔹 Para Qué**: Garantizar que el cambio de estado y el mensaje de Outbox sean indivisibles.
*   **🔹 Cómo**:
    *   **Scope**: Handler completo vía MediatR Pipeline.
    *   **Inclusiones**: Mutación del Agregado + Registro Outbox.
    *   **Exclusiones**: Llamadas externas de red.

### 4.4 Control de Concurrencia Optimista
*   **🔹 Qué**: Estrategia de prevención de sobreescritura de datos (Lost Updates).
*   **🔹 Por Qué**: Múltiples operarios o procesos pueden intentar modificar el mismo Agregado simultáneamente.
*   **🔹 Para Qué**: Mantener la integridad de los datos industriales sin incurrir en locks de base de datos costosos.
*   **🔹 Cómo**: Utilizando **RowVersion/Timestamp** vía EF Core. Ante conflicto, se rechaza el comando o se reintenta según política.

### 4.5 Política de Retry en Commands (Resiliencia Transitoria)
*   **🔹 Qué**: Reintento automático de operaciones fallidas por causas externas.
*   **🔹 Por Qué**: Deadlocks o timeouts temporales de DB no deben frustrar la operación del usuario.
*   **🔹 Para Qué**: Aumentar la disponibilidad percibida y la robustez ante fallos transitorios.
*   **🔹 Cómo**: Retry con **Jitter + Exponential Backoff** vía Polly (Máximo 3 intentos), condicionado a la idempotencia del comando.

### 4.6 Idempotency Persistence Strategy (Commands)
*   **🔹 Qué**: Almacenamiento persistente de resultados de comandos ejecutados.
*   **🔹 Por Qué**: Los reintentos del cliente pueden reenviar comandos ya procesados.
*   **🔹 Para Qué**: Garantizar que un comando se ejecute exactamente una vez, devolviendo la respuesta almacenada en intentos duplicados.
*   **🔹 Cómo**: Tabla `CommandDeduplication` con clave `(IdempotencyKey + TenantId)` y TTL de 24h.

### 4.7 Backpressure & Throughput Control
*   **🔹 Qué**: Gestión del flujo de carga para proteger la estabilidad del sistema.
*   **🔹 Por Qué**: Picos de eventos pueden saturar la base de datos o el procesador de Jobs.
*   **🔹 Para Qué**: Garantizar que el sistema degrade su rendimiento con gracia en lugar de colapsar.
*   **🔹 Cómo**:
    *   **Batch Processing**: Consumo por lotes.
    *   **Rate Limiting**: En la ingesta de la API.
    *   **Consumer Lag Monitoring**: Alerta si se supera el SLO de proyección.

---

## 5. Fronteras de Ejecución (Handlers y Consumidores)

### 5.1 Blindaje del Handler (Orquestación Transaccional)
*   **🔹 Qué**: Restricciones lógicas sobre el orquestador de casos de uso.
*   **🔹 Por Qué**: Permitir lógica de negocio en el Handler fragmenta el dominio y dificulta el mantenimiento.
*   **🔹 Para Qué**: Asegurar que el dominio permanezca puro y que el Handler solo gestione la infraestructura y la transacción.
*   **🔹 Cómo**: Limitando el Handler a modificar **un solo Aggregate Root** y propagando el `CorrelationId`.

### 5.2 Tipos y Responsabilidades de Consumidores
*   **🔹 Qué**: Categorización de los suscriptores asíncronos del sistema.
*   **🔹 Por Qué**: Diferentes tipos de proyecciones tienen diferentes requisitos de consistencia y latencia.
*   **🔹 Para Qué**: Especializar el procesamiento según la necesidad del negocio (UI, ReadModels, Integración).
*   **🔹 Cómo**:
    | Tipo | Responsabilidad | Consistencia |
    | :--- | :--- | :--- |
    | **Projection** | Actualizar `ReadModels` materializados. | Eventual |
    | **Realtime** | Notificar a UI vía SignalR Hubs. | Inmediata (UI) |
    | **Integration** | Notificar a sistemas externos. | Eventual |

### 5.3 Read-Your-Write Consistency Strategy (UX Industrial)
*   **🔹 Qué**: Patrón de diseño para mitigar la percepción de latencia en sistemas eventualmente consistentes.
*   **🔹 Por Qué**: El usuario espera ver cambios inmediatos tras una acción, pero las proyecciones tardan hasta 2s.
*   **🔹 Para Qué**: Mejorar la experiencia de usuario (UX) sin comprometer la escalabilidad del CQRS físico.
*   **🔹 Cómo**:
    *   **Write Model Return**: Devolver el estado actualizado en el Command.
    *   **UI Optimistic State**: Manejo de estados locales en Angular.

### 5.4 Error Contract Standard (Consistencia de API)
*   **🔹 Qué**: Esquema inmutable de respuestas de fallo.
*   **🔹 Por Qué**: El frontend necesita una forma predecible de procesar y mostrar errores industriales.
*   **🔹 Para Qué**: Facilitar el diagnóstico mediante el `correlationId` y garantizar la consistencia en todos los endpoints.
*   **🔹 Cómo**: Estructura JSON con `code`, `message`, `correlationId` y `details`.

### 5.5 Security Enforcement
*   **🔹 Qué**: Reglas de protección de acceso y aislamiento de datos.
*   **🔹 Por Qué**: Un sistema industrial multi-tenant requiere garantías absolutas contra fugas de datos y accesos no autorizados.
*   **🔹 Para Qué**: Proteger la propiedad intelectual de la planta y cumplir con normativas de seguridad.
*   **🔹 Cómo**:
    *   **Commands**: RBAC fuerte y Claims obligatorias.
    *   **Queries**: Filtrado automático e implícito por `TenantId` en la capa de infraestructura.

---

## 6. 📑 02.A — Architecture Decision Records (ADR - Patrón Qué/Por Qué/Para Qué/Cómo)

### **ADR-001: Modular Monolith + Vertical Slice Architecture**
*   **🔹 Qué**: Organización del código por funcionalidades verticales en lugar de capas técnicas horizontales.
*   **🔹 Por Qué**: La arquitectura de capas tradicional genera acoplamiento lateral y dispersa la lógica.
*   **🔹 Para Qué**: Maximizar la cohesión y permitir que cada funcionalidad evolucione independientemente.
*   **🔹 Cómo**: Slices autónomos que contienen Endpoint, Handler, Dominio y Persistencia.

### **ADR-002: CQRS Estricto (Separación Física)**
*   **🔹 Qué**: Separación absoluta de los modelos de datos para lectura y escritura.
*   **🔹 Por Qué**: Las necesidades de visualización degradan el rendimiento de la base de datos transaccional.
*   **🔹 Para Qué**: Optimizar el rendimiento de las consultas masivas sin bloquear la ejecución de comandos.
*   **🔹 Cómo**: DB de Escritura (EF) y DB de Lectura (ReadModels materializados).

### **ADR-003: EF Core (Write) + Dapper (Read)**
*   **🔹 Qué**: Uso de diferentes ORMs/Acceso a datos según el modelo del CQRS.
*   **🔹 Por Qué**: EF Core es excelente para transaccionalidad; Dapper es inbatible en velocidad de lectura.
*   **🔹 Para Qué**: Obtener seguridad transaccional en mutaciones y latencia mínima en visualizaciones.
*   **🔹 Cómo**: EF Core para el ciclo del Agregado; Dapper para SQL crudo en ReadModels.

### **ADR-004: Outbox Pattern Obligatorio**
*   **🔹 Qué**: Persistencia de eventos en la misma transacción que el estado.
*   **🔹 Por Qué**: Evitar el problema de "Dual Writes" y la inconsistencia estado-evento.
*   **🔹 Para Qué**: Garantizar que ningún evento se pierda si el proceso falla tras el commit.
*   **🔹 Cómo**: Tabla Outbox compartiendo transacción con la entidad de negocio.

### **ADR-005: Redis como Cache Derivado**
*   **🔹 Qué**: Uso de almacenamiento en memoria para datos volátiles.
*   **🔹 Por Qué**: Latencia mínima en deduplicación y estados rápidos.
*   **🔹 Para Qué**: Acelerar validaciones sin sobrecargar la base de datos SQL.
*   **🔹 Cómo**: Redis como caché efímero; nunca como fuente de verdad.

### **ADR-006: Un Command = Un Aggregate Root**
*   **🔹 Qué**: Limitación del alcance transaccional de un comando de escritura.
*   **🔹 Por Qué**: Transacciones multi-agregado causan deadlocks e inconsistencia distribuida.
*   **🔹 Para Qué**: Mantener la simplicidad y los límites claros de consistencia.
*   **🔹 Cómo**: Restricción forzada en el Handler para mutar solo un Agregado por transacción.

### **ADR-007: Projections vía Jobs (SLO de Latencia)**
*   **🔹 Qué**: Desacoplamiento de la actualización de ReadModels del flujo de la API.
*   **🔹 Por Qué**: Cálculos complejos de OEE degradarían el tiempo de respuesta del comando.
*   **🔹 Para Qué**: Mantener la latencia de la API baja y cumplir con los SLOs de respuesta.
*   **🔹 Cómo**: Workers asíncronos procesando eventos y materializando tablas de dashboard.

### **ADR-008: SignalR Reactivo Post-Commit**
*   **🔹 Qué**: Empuje de datos a la UI basado en eventos persistidos.
*   **🔹 Por Qué**: El usuario necesita ver cambios sin refrescar la página.
*   **🔹 Para Qué**: Ofrecer una interfaz moderna y reactiva sincronizada con el estado real.
*   **🔹 Cómo**: Suscripción de SignalR a los Integration Events tras su publicación.

---

## 7. 📑 02.B — Enforcement Checklist (Gobernanza de Código)
*   **🔹 Qué**: Lista de validación obligatoria para Pull Requests.
*   **🔹 Por Qué**: Asegurar el cumplimiento de los estándares arquitectónicos sin depender solo de la memoria del revisor.
*   **🔹 Para Qué**: Mantener la salud del sistema y evitar la introducción de deuda técnica.
*   **🔹 Cómo**:
    *   **✅ Commands**: ¿Usa EF Core? ¿Modifica un solo Aggregate? ¿Tiene `IdempotencyKey`?.
    *   **✅ Queries**: ¿Usa Dapper? ¿Incluye filtro por `TenantId`? ¿ReadModels materializados?.
    *   **✅ Eventos**: ¿Emitidos desde Aggregate? ¿Versionados? ¿Consumidores idempotentes?.

---

## 8. Anti-Patterns Prohibidos (Production-Grade)
*   **🔹 Qué**: Lista negra de prácticas técnicas inaceptables en el proyecto ORION.
*   **🔹 Por Qué**: Estas prácticas son las causas raíz de la degradación de sistemas industriales.
*   **🔹 Para Qué**: Prevenir proactivamente fallos críticos y garantizar la mantenibilidad.
*   **🔹 Cómo**:
    | Anti-Pattern | Regla de Oro | Impacto |
    | :--- | :--- | :--- |
    | **Bypass Dominio** | No SQL UPDATE directo. | Ruptura de invariantes. |
    | **Fat Handler** | Handler orquesta, Dominio decide. | Código procedural. |
    | **Dual Writes** | Prohibido publicar sin Outbox. | Inconsistencia crítica. |
    | **Silent Failures** | Prohibido capturar y callar excepciones. | Debugging imposible. |

---

## 9. Principio Rector del Proyecto ORION
> **"La estructura del código existe para proteger activamente las invariantes del dominio industrial. La arquitectura gestiona el fallo como una invariante más; si un proceso no es atómico, trazable e idempotente, el sistema no es apto para producción."**

---

## 10. SLOs Operativos (Service Level Objectives)
*   **🔹 Qué**: Compromisos de rendimiento técnico del sistema.
*   **🔹 Por Qué**: El negocio industrial requiere garantías de tiempo para la toma de decisiones.
*   **🔹 Para Qué**: Medir la salud del sistema y priorizar tareas de optimización.
*   **🔹 Cómo**:
    *   **Command Latency**: < 300ms (p95).
    *   **Query Latency**: < 200ms (p95).
    *   **Projection Delay**: < 2s.
    *   **Outbox Delivery**: < 5s.

---

## 11. Runtime & Deployment Architecture (Topology)
*   **🔹 Qué**: Topología de ejecución y despliegue basada en contenedores.
*   **🔹 Por Qué**: Las cargas de API y procesamiento asíncrono requieren estrategias de escalado diferentes.
*   **🔹 Para Qué**: Garantizar alta disponibilidad, aislamiento de fallos y escalabilidad independiente.
*   **🔹 Cómo**:
    *   **Infraestructura**: Kubernetes (AKS/EKS).
    *   **Pods**: Separación en API Pods (HPA) y Worker Pods (Jobs).
    *   **Persistencia**: SQL Server transaccional + Réplicas de lectura.
    *   **Mensajería**: Broker (Service Bus/Kafka) + Redis Cluster.

---

## 12. Observability Model (Distributed Tracing & Metrics)
*   **🔹 Qué**: Modelo de instrumentación para monitoreo en producción.
*   **🔹 Por Qué**: Los sistemas distribuidos son inobservables sin trazabilidad explícita.
*   **🔹 Para Qué**: Facilitar el diagnóstico de errores y medir el cumplimiento de SLOs.
*   **🔹 Cómo**:
    *   **Tracing**: OpenTelemetry con propagación de `CorrelationId`.
    *   **Logs**: Estructurados en JSON con contexto de tenant y operación.
    *   **Métricas**: Throughput, Lag de consumidores y ratio de Dead Letters.

---

## 13. Data Governance & Schema Strategy
*   **🔹 Qué**: Reglas de gestión y evolución de datos persistentes.
*   **🔹 Por Qué**: Cambios desordenados en DB causan paradas de planta y pérdida de integridad.
*   **🔹 Para Qué**: Asegurar la evolución segura del esquema y el cumplimiento de auditoría industrial.
*   **🔹 Cómo**:
    *   **Naming**: `snake_case` obligatorio en DB.
    *   **Versiones**: Migraciones **Forward-Only** vía EF Core.
    *   **Auditoría**: Campos `created_at`, `updated_at`, `created_by` obligatorios en toda tabla.

---

## 14. Security Architecture (Deep Model)
*   **🔹 Qué**: Modelo de protección multicapa para identidad y datos.
*   **🔹 Por Qué**: El entorno industrial es crítico; un fallo de seguridad puede comprometer la producción física.
*   **🔹 Para Qué**: Garantizar confidencialidad, integridad y disponibilidad bajo estándares empresariales.
*   **🔹 Cómo**:
    *   **Auth**: JWT (short-lived) + Refresh Tokens persistidos.
    *   **AuthZ**: RBAC granular (Tenant/Plant/Line).
    *   **DB**: **Row-Level Security (RLS)** para aislamiento total entre clientes.
    *   **Infra**: Rate limiting e Idempotencia contra ataques de repetición.

---

## 15. Disaster Recovery (DR) Strategy
*   **🔹 Qué**: Plan de continuidad ante fallos catastróficos.
*   **🔹 Por Qué**: La pérdida de datos o tiempos de caída prolongados son inaceptables en MES.
*   **🔹 Para Qué**: Definir los tiempos de recuperación y puntos de pérdida tolerados.
*   **🔹 Cómo**:
    *   **Backups**: Full diario + Incremental 15 min + Transaction Log 5 min.
    *   **Métricas**: **RPO** (5 min) / **RTO** (30 min).
    *   **Infra**: Failover automático de réplicas de lectura.

---

## 16. Delivery Pipeline & Quality Gates
*   **🔹 Qué**: Proceso automatizado de integración y despliegue continuo (CI/CD).
*   **🔹 Por Qué**: El despliegue manual introduce errores y rompe las reglas arquitectónicas.
*   **🔹 Para Qué**: Proteger la rama principal (main) y garantizar la calidad del código en cada commit.
*   **🔹 Cómo**:
    *   **Stages**: Build → Test (Unit/Arch) → Security Scan → Deploy.
    *   **Gates**: Cobertura ≥ 80%, 0 vulnerabilidades críticas, aprobación ADR obligatoria.

---

## 17. Release Management Strategy
*   **🔹 Qué**: Estrategia de entrega de funcionalidades a los usuarios de planta.
*   **🔹 Por Qué**: Desplegar grandes cambios de golpe aumenta el riesgo de parada de planta.
*   **🔹 Para Qué**: Permitir despliegues granulares y reversibles con impacto cero.
*   **🔹 Cómo**: **Feature Flags** para activación progresiva y **Blue/Green Deployment** para rollouts seguros.

---

## 18. Cost & Performance Awareness
*   **🔹 Qué**: Optimización operativa de recursos y latencia.
*   **🔹 Por Qué**: La ineficiencia técnica se traduce en altos costos de nube y lentitud en planta.
*   **🔹 Para Qué**: Mantener la rentabilidad del sistema y cumplir con los SLOs de alta carga.
*   **🔹 Cómo**:
    *   **Caching**: TTLs agresivos pero consistentes.
    *   **Métricas**: Control de cardinalidad para evitar explosión de costos.
    *   **Límites**: Cuotas de recursos por Job/Pod.

---

## 19. Standardized Contracts & Naming
*   **🔹 Qué**: Convenciones globales de comunicación y codificación.
*   **🔹 Por Qué**: La falta de estándares genera fricción entre frontend, backend e infraestructura.
*   **🔹 Para Qué**: Facilitar el desarrollo y la integración entre diferentes componentes del sistema.
*   **🔹 Cómo**:
    *   **Naming**: `PascalCase` (C#), `camelCase` (JSON).
    *   **Timeouts**: HTTP (30s), DB (10s), Broker (60s).

---

## 20. Execution Model (Async & Concurrency)
*   **🔹 Qué**: Modelo de gestión de hilos y ejecución asíncrona.
*   **🔹 Por Qué**: Las llamadas bloqueantes causan saturación de recursos y degradan la escalabilidad.
*   **🔹 Para Qué**: Garantizar que el sistema soporte alta carga concurrente sin colapsar.
*   **🔹 Cómo**:
    *   **Async First**: 100% `async/await` en toda la cadena.
    *   **Safe-guards**: `ConfigureAwait(false)`, CancellationToken obligatorio y prohibición absoluta de `.Result/.Wait()`.

---

## 21. API Versioning Strategy
*   **🔹 Qué**: Estrategia de evolución para interfaces públicas.
*   **🔹 Por Qué**: Los cambios disruptivos rompen a los clientes que no pueden actualizarse de inmediato.
*   **🔹 Para Qué**: Permitir la evolución de la API manteniendo la compatibilidad hacia atrás.
*   **🔹 Cómo**: Versionado por URL (`/v1/...`), soporte de 2 versiones activas y ciclo de deprecación de 90 días.

---

## 22. Read Model Evolution & Zero Downtime
*   **🔹 Qué**: Actualización de esquemas de lectura sin paradas de servicio.
*   **🔹 Por Qué**: Refactorizar ReadModels no debe impactar la visualización actual de los dashboards.
*   **🔹 Para Qué**: Garantizar disponibilidad continua durante cambios estructurales en los datos de lectura.
*   **🔹 Cómo**: Construcción paralela de tablas (ej: `oee_v2`) mediante Event Replay y cambio atómico final.

---

## 23. Resilience Patterns (Circuit Breaker & Bulkhead)
*   **🔹 Qué**: Patrones avanzados de tolerancia a fallos distribuidos.
*   **🔹 Por Qué**: Un fallo en una dependencia (DB/Redis) no debe propagarse por todo el sistema.
*   **🔹 Para Qué**: Aislar fallos y permitir que el sistema opere en modo degradado en lugar de caída total.
*   **🔹 Cómo**: **Circuit Breaker** para dependencias externas y **Bulkhead** para aislamiento de recursos por tipo de carga.

---

## 24. Consistency Model Contract
*   **🔹 Qué**: Definición de garantías de veracidad de datos en el tiempo.
*   **🔹 Por Qué**: Negocio necesita saber qué datos son 100% reales y cuáles pueden tener retraso.
*   **🔹 Para Qué**: Evitar ambigüedades en auditorías y toma de decisiones críticas.
*   **🔹 Cómo**:
    *   **Fuerte (ACID)**: Mutaciones de estado.
    *   **Eventual (BASE)**: Dashboards y métricas (< 2s).

---

## 25. Bounded Contexts (DDD Boundaries)
*   **🔹 Qué**: Delimitación lógica de las áreas del dominio de negocio.
*   **🔹 Por Qué**: Un dominio monolítico gigante se vuelve inmanejable y difícil de escalar.
*   **🔹 Para Qué**: Facilitar la comprensión del sistema y preparar el camino hacia microservicios.
*   **🔹 Cómo**: División formal en **Production**, **Monitoring** e **Integration Contexts**.

---

## 26. Security Hardening (Enterprise Level)
*   **🔹 Qué**: Fortalecimiento operativo de la seguridad de infraestructura.
*   **🔹 Por Qué**: Los despliegues remotos están expuestos a amenazas que no existen en local.
*   **🔹 Para Qué**: Garantizar que el sistema sea resistente a ataques dirigidos y fugas accidentales.
*   **🔹 Cómo**: Rotación de secretos (Key Vault), Audit Trail inmutable (WORM) y Managed Identities.

---

## 27. Testing Strategy (High Fidelity)
*   **🔹 Qué**: Marco formal de validación de calidad y lógica.
*   **🔹 Por Qué**: Los tests sin estrategia no garantizan la ausencia de regresiones críticas.
*   **🔹 Para Qué**: Asegurar que cada capa del sistema funcione según lo especificado.
*   **🔹 Cómo**:
    *   **Unit**: Dominio puro.
    *   **Integration**: DB real con Testcontainers.
    *   **Contract**: APIs y Eventos (Pact).
    *   **Load**: Validación de SLOs.

---

## 28. Failure Scenarios & Self-Healing
*   **🔹 Qué**: Definición de comportamientos automáticos ante fallos críticos.
*   **🔹 Por Qué**: El sistema debe saber qué hacer cuando la infraestructura falla sin intervención humana.
*   **🔹 Para Qué**: Minimizar el tiempo de caída y garantizar la integridad ante desastres parciales.
*   **🔹 Cómo**: Fallback a caché si DB cae, acumulación en Outbox si Broker falla, validación en DB si Redis muere.

---

## 29. Canonical Business Flow (Order → OEE → GAP)
*   **🔹 Qué**: Flujo canónico de ejecución de negocio orquestado.
*   **🔹 Por Qué**: Sin un flujo estándar, cada desarrollador implementa la lógica de forma diferente.
*   **🔹 Para Qué**: Garantizar la coherencia operativa y la precisión de los cálculos industriales.
*   **🔹 Cómo**:
    1.  **Command** → 2. **Aggregate** (Event) → 3. **Outbox** → 4. **Broker** → 5. **Consumers** (OEE, Gap, UI).

---

## 30. Explicit Integration Event Contract
*   **🔹 Qué**: Especificación técnica del sobre de mensajes de integración.
*   **🔹 Por Qué**: La ambigüedad en los contratos de eventos causa fallos de integración difíciles de depurar.
*   **🔹 Para Qué**: Proporcionar una referencia clara para el desarrollo de consumidores y productores.
*   **🔹 Cómo**:
    ```json
    {
      "eventId": "uuid", "eventType": "Type", "eventVersion": 1,
      "tenantId": "id", "correlationId": "trace",
      "payload": { ... }
    }
    ```

---

## 31. Industrial OEE Model (Calculation Logic)
*   **🔹 Qué**: Definición matemática oficial para el cálculo de eficiencia.
*   **🔹 Por Qué**: Cada implementación de MES puede tener interpretaciones distintas de OEE.
*   **🔹 Para Qué**: Garantizar que las métricas mostradas sean auditables y alineadas con estándares industriales.
*   **🔹 Cómo**: Fórmula `OEE = Availability × Performance × Quality` aplicada de forma incremental por eventos.

---

## 32. Gap Detection Logic & Types
*   **🔹 Qué**: Motor de reglas para identificación de desviaciones operativas.
*   **🔹 Por Qué**: Detectar fallos a posteriori no ayuda a la mejora continua; se necesita detección en tiempo real.
*   **🔹 Para Qué**: Convertir los datos de planta en alertas accionables e indicadores de pérdida.
*   **🔹 Cómo**: Detección de Downtime, Speed Loss y Quality Loss mediante comparativa con tiempos ideales.

---

## 33. Event Idempotency & Deduplication Contract
*   **🔹 Qué**: Contrato técnico para la gestión de duplicados en el bus de eventos.
*   **🔹 Por Qué**: El procesamiento doble de un evento de producción corrompe el OEE acumulado.
*   **🔹 Para Qué**: Asegurar que cada evento de planta impacte exactamente una vez en los ReadModels.
*   **🔹 Cómo**: Key: `EventId`, Store: Redis, TTL: 48h, Estrategia: Ignore + Log.

---

## 34. ReadModel Materialized Schema (Example)
*   **🔹 Qué**: Estructura de las tablas de datos optimizadas para visualización.
*   **🔹 Por Qué**: Consultar el Write Model para dashboards es lento y costoso.
*   **🔹 Para Qué**: Proporcionar datos pre-calculados que el frontend pueda consumir en < 200ms.
*   **🔹 Cómo**: Tablas planas (ej: `oee_dashboard_v1`) materializadas por consumidores asíncronos.

---

## 35. Architectural Slicing Rules (The Gold Rule)
*   **🔹 Qué**: Restricciones de dependencia entre módulos verticales.
*   **🔹 Por Qué**: Las dependencias cruzadas entre slices crean un "Big Ball of Mud" difícil de refactorizar.
*   **🔹 Para Qué**: Mantener la independencia de los módulos y facilitar la futura extracción a servicios.
*   **🔹 Cómo**: **Prohibido** dependencia lateral (`Orders` → `Gaps`). **Permitido** dependencia a `Domain` o `Infrastructure`.

---

## 36. Technical Definition of Done (DoD)
*   **🔹 Qué**: Checklist técnico final para considerar una funcionalidad como completada.
*   **🔹 Por Qué**: Olvidar pasos técnicos (como persistencia outbox o telemetría) compromete la calidad de producción.
*   **🔹 Para Qué**: Garantizar que todas las piezas del rompecabezas arquitectónico estén presentes en cada entrega.
*   **🔹 Cómo**: Validación de Command, Aggregate, Event, Outbox, Consumer, ReadModel, Endpoint, Tests y Telemetría.

---

# 🔁 🔧 FLUJO END-TO-END (Runtime View)
*   **🔹 Qué**: Mapa de interacción en tiempo real de los componentes.
*   **🔹 Por Qué**: Visualizar el flujo completo ayuda a entender la relación entre modelos ACID y BASE.
*   **🔹 Para Qué**: Proporcionar una guía visual rápida para el debugging y diseño de nuevos flujos.
*   **🔹 Cómo**:
```text
[UI] --(Command)--> [Handler] --(ACID)--> [DB + Outbox]
                                              ↓
[Dashboard] <--(Query)-- [Dapper] <--(ReadModels)-- [Consumers] <--(Broker)-- [Dispatcher]
```

---

# 🧠 RESULTADO FINAL (Valor de Negocio)
*   **🔹 Qué**: Resumen del impacto directo de la arquitectura en la operación.
*   **🔹 Por Qué**: La tecnología debe estar al servicio de la eficiencia de planta.
*   **🔹 Para Qué**: Demostrar el éxito del diseño en términos industriales.
*   **🔹 Cómo**:
    *   ✔ **Orden determinístico** por máquina.
    *   ✔ **OEE consistente** y auditable.
    *   ✔ **GAPs detectados** en tiempo real.
    *   ✔ **UI reactiva** y escalabilidad garantizada.