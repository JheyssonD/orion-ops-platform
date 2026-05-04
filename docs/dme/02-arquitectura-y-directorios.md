# 📑 02. Arquitectura de Software y Estructura de Directorios (Industrial-Grade)

## 1. Patrón Arquitectónico: Modular Monolith + VSA + CQRS
*   **🔹 Qué**: Un Monolito Modular organizado por **Vertical Slices** con separación física absoluta de modelos de lectura y escritura (**CQRS**).
*   **🔹 Por Qué**: Las arquitecturas de capas tradicionales dispersan la lógica de una funcionalidad en múltiples archivos distantes, facilitando el acoplamiento accidental. El CQRS físico evita que las necesidades de visualización (lectura) contaminen las reglas de integridad y consistencia (escritura).
*   **🔹 Para Qué**: Maximizar la cohesión operativa, permitir que cada funcionalidad evolucione independientemente y garantizar que el sistema pueda extraerse a microservicios en el futuro sin reingeniería.
*   **🔹 Cómo**: Implementando cada caso de uso como una "rebanada" vertical autónoma que contiene su propio flujo *end-to-end* (Endpoint → Handler → Dominio → Persistencia).
*   **🔹 Consistencia**: El sistema define límites claros de consistencia según el contexto operativo:

| Contexto | Tipo de Consistencia | Latencia Objetivo |
| :--- | :--- | :--- |
| **Order Execution** | Strong (ACID) | < 100ms |
| **Machine State** | Strong (ACID) | < 100ms |
| **OEE / Yield** | Eventual | < 5s |
| **Dashboards** | Eventual | < 2s |
| **Alertas Críticas** | Near-Real-Time | < 500ms |

### 1.1 Matrix de Data Ownership (Source of Truth)
*   **🔹 Qué**: Definición de la autoridad de escritura y lectura para cada entidad core del sistema.
*   **🔹 Por Qué**: En un entorno MES, la ambigüedad sobre qué servicio puede modificar datos causa inconsistencias críticas en el reporte de producción.
*   **🔹 Para Qué**: Garantizar la integridad absoluta de los datos y evitar colisiones de lógica entre módulos.
*   **🔹 Cómo**: Mediante la siguiente matriz de responsabilidades por componente:

| Entidad | Componente Dueño (Write) | Modelo de Lectura (Read) |
| :--- | :--- | :--- |
| **Order / Routing** | `Orders.Command` (Primary) | Materialized View (Derived) |
| **Machine State** | `WorkCenters.Command` (Primary) | Redis Cache + ReadModel |
| **OEE Metrics** | `OeeCalculator` (Job) | Snapshots (Source of Truth) |
| **GAPs / Downtime** | `GapDetector` (Job) | Materialized View (Primary) |


---

## 2. Estructura Maestro de Directorios (COMPLETA Y PROFUNDA)
*   **🔹 Qué**: Una jerarquía de archivos endurecida donde la ubicación del código dicta su función y sus restricciones.
*   **🔹 Por Qué**: El orden físico debe ser el primer mecanismo de defensa contra la erosión del sistema y el desorden arquitectónico.
*   **🔹 Para Qué**: Para que cualquier desarrollador identifique instantáneamente los límites de cada módulo, la dirección de las dependencias y los contratos de persistencia.
*   **🔹 Cómo**: Siguiendo estrictamente esta estructura sin excepciones:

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
*   **🔹 Cómo**: Todo evento debe heredar de una estructura base: `EventId`, `EventType`, `EventVersion`, `OccurredAtUtc`, `TenantId`, `PlantId`, `LineId`, `CorrelationId`, `CausationId`, `Source`.
    *   **`CausationId`**: ID del evento o comando que gatilló este evento (crucial para reconstruir el árbol de causalidad).


### 3.3 Flujo Operativo de Eventos (End-to-End)
Para garantizar la integridad total, se define la secuencia única de ejecución:
1.  **Command**: El operario/sistema emite un comando al `Handler`.
2.  **Domain Execution**: El `Aggregate Root` valida invariantes y genera un `Domain Event`.
3.  **Atomic Transaction**: El `Unit of Work` persiste el estado y el mensaje de `Outbox` en un commit atómico.
4.  **Relay**: El `Outbox Dispatcher` lee el mensaje y lo publica en el `Broker`.
5.  **Consumption**: Los suscriptores (Jobs, Realtime, External) procesan el evento de forma asíncrona para actualizar dashboards o gatillar acciones secundarias.

### 3.4 Event Contract Lifecycle (Versioning & Evolution)
*   **Inmutabilidad**: Los eventos existentes **no se modifican** bajo ninguna circunstancia.
*   **Versionado**: Todo cambio disruptivo requiere una nueva versión (ej: `MachineStarted.v2`).
*   **Lifecycle**:
    1.  **Draft**: Definición del contrato en `Orion.Infrastructure.Messaging`.
    2.  **Active**: Producción y consumo normal.
    3.  **Deprecated**: El evento se emite pero se recomienda migrar.
    4.  **Retired**: El evento ya no se emite; los consumidores de históricos deben soportarlo.

### 3.5 Modelo de Tiempo Industrial (Event Time Contract)
*   **🔹 Qué**: Triple marca temporal estandarizada para todo evento generado en planta.
*   **🔹 Por Qué**: El lag de red o procesamiento no debe sesgar el cálculo histórico de OEE o la detección de GAPs.
*   **🔹 Para Qué**: Asegurar la precisión métrica absoluta y permitir auditorías de latencia en la cadena de ingesta.
*   **🔹 Cómo**: Implementando los campos `eventTime` (origen), `processedTime` (ingesta) y `computedTime` (proyección).
*   **🔹 Política de Late Arrival**: El sistema acepta eventos con un retraso de hasta **15 minutos** para procesamiento en caliente. Eventos con `eventTime` más antiguo disparan una **Correction Task** que marca el OEE Snapshot como `Dirty` y fuerza su recalculación asíncrona.

    Para evitar desviaciones en el cálculo de OEE y GAPs, el sistema distingue tres marcas temporales:
    1.  **`eventTime` (Source)**: Cuándo ocurrió el hecho en el PLC/Máquina. Es la base para el OEE.
    2.  **`processedTime` (Ingestion)**: Cuándo el backend recibió el evento. Detecta el lag del broker.
    3.  **`computedTime` (Projection)**: Cuándo se materializó en el Read Model.

### 3.6 Máquina de Estados Industrial (Standard FSM)
*   **🔹 Qué**: Modelo de estados formalizado y restrictivo para la gestión de equipos y centros de trabajo.
*   **🔹 Por Qué**: La inconsistencia en los estados impide el cálculo automático de disponibilidad y rendimiento (OEE).
*   **🔹 Para Qué**: Facilitar la integración de telemetría y asegurar que las alertas de planta sean coherentes entre líneas.
*   **🔹 Cómo**: Forzando el cumplimiento de los siguientes estados y su matriz de transición:
*   🟢 **Running**: Producción normal.
*   🟡 **Idle**: Máquina lista pero sin carga de trabajo.
*   🟠 **Setup**: Cambio de molde o preparación.
*   🔴 **Down**: Falla técnica o mantenimiento.
*   ⚪ **Blocked / Starved**: Espera por material (Upstream/Downstream).

| Desde \ Hacia | Running | Idle | Setup | Down | Blocked |
| :--- | :---: | :---: | :---: | :---: | :---: |
| **Running** | - | ✅ | ✅ | ✅ | ✅ |
| **Idle** | ✅ | - | ✅ | ✅ | ✅ |
| **Setup** | ✅ | ✅ | - | ✅ | ✅ |
| **Down** | ❌ | ✅ | ✅ | - | ❌ |
| **Blocked** | ✅ | ✅ | ✅ | ✅ | - |
*Nota: Prohibido pasar de Down a Running sin una transición intermedia de validación (Idle/Setup).*

### 3.7 Control de Concurrencia y Durabilidad
*   **🔹 Optimistic Concurrency**: Se utiliza `RowVersion` (Timestamp) en todos los Agregados para manejar conflictos de edición.
*   **🔹 Semantic Lock**: Para recursos compartidos críticos (como un Slot de Producción), se implementa un bloqueo semántico opcional que garantiza que solo un proceso escriba a la vez.
*   **🔹 Durabilidad**: Todos los cambios de estado deben incluirse en una transacción de base de datos que también incluya el mensaje en la tabla Outbox para garantizar la atomicidad.

### 3.8 Dead Letter Channel (DLC)
*   **🔹 Por Qué**: Fallos de serialización, validación o procesamiento corrupto de eventos en el broker pueden bloquear la tubería de datos.
*   **🔹 Para Qué**: Aislar mensajes problemáticos sin detener el procesamiento del resto del flujo, permitiendo intervención manual.
*   **🔹 Cómo**: Se configura un "Canal de Letras Muertas" (cola o tabla específica) donde se envían eventos que fallan múltiples reintentos. Un operador puede inspeccionar, corregir y reenviar el mensaje.

*   **🔹 Event Envelope**: Metadata obligatoria (`CorrelationId`, `CausationId`, `TenantId`).
*   **🔹 Time Model**: Triple marca temporal (`eventTime`, `processedTime`, `computedTime`).
*   **🔹 Late Arrival**: Ventana de 15 min. Eventos excedidos disparan `Correction Tasks`.



---

## 4. Infraestructura, Resiliencia y Persistencia

### 4.1 Resiliencia del Outbox Dispatcher
*   **🔹 Qué**: Componente de retransmisión con políticas de reintento y manejo de **Poison Messages**.
*   **🔹 Por Qué**: Los sistemas distribuidos fallan; un error en la publicación no debe corromper la transacción de la DB ni perderse silenciosamente.
*   **🔹 Para Qué**: Asegurar la consistencia eventual entre el estado del dominio y los dashboards reactivos de planta.
*   **🔹 Cómo**: Aplicando **Backoff Exponencial** en reintentos y moviendo mensajes a una **Dead Letter Table (Poison Queue)** tras 5 intentos fallidos. Cada mensaje envenenado publica un `InfrastructureAlertEvent` para intervención humana inmediata.


### 4.2 Idempotency System Model (Centralized)
*   **🔹 Qué**: Framework unificado de deduplicación aplicado en tres capas de la arquitectura.
*   **🔹 Por Qué**: La entrega *at-least-once* de los brokers puede duplicar transacciones, corrompiendo estados financieros y operativos.
*   **🔹 Para Qué**: Garantizar que el procesamiento de cualquier acción tenga el mismo efecto sin importar las retransmisiones.
*   **🔹 Cómo**: Validando el `EventId` o `Idempotency-Key` contra un Store (Redis/DB) en API, Handlers y Consumers.

### 4.3 Matriz de Recuperación ante Fallos (Failure Matrix)
*   **🔹 Qué**: Mapa de contingencia técnica que define la respuesta del sistema ante fallos por capa.
*   **🔹 Por Qué**: Un sistema MES industrial debe autogestionar el fallo para no detener la visibilidad operativa de la planta.
*   **🔹 Para Qué**: Maximizar la disponibilidad del sistema y asegurar que no existan pérdidas de datos silenciosas.
*   **🔹 Cómo**: Ejecutando las siguientes estrategias de recuperación:

| Componente | Tipo de Fallo | Estrategia de Recuperación |
| :--- | :--- | :--- |
| **Handler** | Exception / Timeout | Retry (3x) + Circuit Breaker |
| **Outbox Relay** | Broker Down | Backoff Exponencial Infinito |
| **Consumer** | Logic Error | Dead Letter Queue (Manual Review) |
| **Projection** | Drift / Inconsistency | **Partial Replay**: Re-proyección selectiva por `TenantId` o `AggregateId` usando el historial de Outbox filtrado. |
| **Full System** | Disaster Recovery | **Bootstrap Sequence**: (1) Seed de Infra, (2) Re-hidratación de Cache de estados, (3) Replay histórico en modo Shadow, (4) Cutover de tráfico. |



### 4.4 Definición del Unit of Work y Persistencia Híbrida
El **Unit of Work** es gestionado por el `DbContext` de EF Core a través de un **MediatR Pipeline Behavior**. Durante `SaveChangesAsync()`:
1.  **Collection**: Se recolectan todos los `Domain Events` de las entidades del agregado.
2.  **Transformation**: Se mapean los eventos internos a `Integration Events` (contratos públicos).
3.  **Persistence**: Se insertan las filas en la tabla `Outbox` dentro del contexto transaccional actual.
4.  **Atomic Commit**: Se ejecuta la transacción en SQL Server, garantizando que el estado y el evento se guarden o fallen juntos.

### 4.5 Política de Retención y Archivado (Data Lifecycle)
*   **🔹 Qué**: Gestión del crecimiento de datos transaccionales y de mensajería.
*   **🔹 Por Qué**: El crecimiento infinito de la tabla `Outbox` degrada el rendimiento de los índices y la latencia de escritura.
*   **🔹 Para Qué**: Mantener la base de datos "lean" y garantizar el rendimiento a largo plazo (Día 365+).
*   **🔹 Cómo**: Aplicando las siguientes reglas de purga:
    *   **Outbox Success**: Eliminación física tras **15 días** de publicación confirmada.
    *   **Outbox Poison**: Permanencia de **90 días** para auditoría forense antes de mover a `Cold Storage`.
    *   **Domain Events**: Eventos de más de **1 año** se archivan en `Cold Storage` (Parquet/S3) tras generar un `Aggregate Snapshot` consolidado.


---

## 5. Fronteras de Ejecución (Handlers y Consumidores)

### 5.1 Blindaje del Handler (Orquestación Transaccional)
*   **🔹 Qué**: Un orquestador restringido que actúa como frontera de la **Unit of Work**.
*   **🔹 Por Qué**: Permitir lógica de decisión en el Handler degrada el modelo en uno procedural e inconsistente.
*   **🔹 Para Qué**: Asegurar que toda mutación sea atómica, trazable e idempotente.
*   **🔹 Cómo**: Limitando el Handler a modificar estrictamente **un Aggregate Root** por transacción.
*   **🔹 Control de Concurrencia**: Implementación obligatoria de **Optimistic Concurrency** mediante `RowVersion`.
    *   **Conflicto en Command**: La API devuelve `409 Conflict`. La UI debe re-leer el estado y notificar al usuario para re-intentar.
    *   **Conflicto en Event/Job**: Reintento automático con **Backoff Exponencial** (max 3 veces) antes de derivar a `Poison Queue`.
*   **🔹 Semántica de Comandos**:


    *   **Idempotentes**: Ejecución segura múltiple (ej: `SyncStatus`).
    *   **Compensables**: Pueden revertirse mediante un comando inverso (Saga-like).
    *   **Side-Effect Only**: Generan acciones externas sin mutar el estado core directamente.


### 5.2 Tipos y Responsabilidades de Consumidores
| Tipo de Consumidor | Responsabilidad Técnica | Consistencia |
| :--- | :--- | :--- |
| **Projection Consumers** | Construir y actualizar `ReadModels` materializados en la DB de lectura. | Eventual |
| **Realtime Consumers** | Notificar cambios de estado a la UI mediante SignalR Hubs. | Inmediata (UI) |
| **Integration Consumers** | Notificar cambios a sistemas externos o disparar flujos en otros módulos. | Eventual |

### 5.3 Estrategia de Schema Evolution (Dual Projection)
*   **🔹 Qué**: Mecanismo de actualización de ReadModels sin tiempo de inactividad operativa.
*   **🔹 Por Qué**: Los dashboards de planta deben permanecer activos durante las migraciones de estructura de datos.
*   **🔹 Para Qué**: Permitir la evolución continua de la analítica sin impactar la operación real.
*   **🔹 Cómo**: Siguiendo el ciclo de vida: Shadow Mode -> Catch-up -> Cutover -> Decommission.

### 5.4 Política de Comunicación Inter-Slice (Anti-Coupling)
*   **🔹 Qué**: Regla estricta de aislamiento entre Vertical Slices.
*   **🔹 Por Qué**: Las llamadas directas entre módulos (ej. `OrdersHandler` llamando a `OeeService`) recrean el monolito acoplado.
*   **🔹 Para Qué**: Permitir que cada módulo sea desplegado, escalado o migrado a microservicio de forma independiente.
*   **🔹 Cómo**: 
    1.  **Prohibido**: Inyectar servicios o repositorios de un Slice en otro.
    2.  **Permitido**: Publicar un `Integration Event` y que el otro Slice lo consuma asíncronamente.
    3.  **Permitido**: Realizar una consulta de lectura (Query) a través de la API Gateway o ReadModel si es estrictamente necesario (BFF pattern).



---

## 6. 📑 02.A — Architecture Decision Records (ADR - Detalle Total)

### **ADR-001: Modular Monolith + Vertical Slice Architecture**
*   **Contexto**: La arquitectura de capas tradicional (N-Tier) genera acoplamiento lateral, dificultando la evolución de módulos industriales complejos.
*   **Decisión**: Organizar el código por **Vertical Slices** (negocio) en lugar de capas (técnico). Cada slice es autónomo.
*   **Consecuencias**: Alta cohesión. Cada slice puede ser testeado y desplegado de forma independiente. Facilita el "Refactoring to Microservices" futuro.

### **ADR-002: CQRS Estricto (Separación Física)**
*   **Contexto**: Los requerimientos de lectura (Dashboards, OEE) tienen necesidades de performance diametralmente opuestas a la escritura (Start/End Operation).
*   **Decisión**: Separación física de modelos. El modelo de escritura protege invariantes; el modelo de lectura entrega datos materializados.
*   **Consecuencias**: Se eliminan bloqueos (locks) innecesarios en la DB transaccional al usar bases de lectura optimizadas.

### **ADR-003: EF Core (Write) + Dapper (Read)**
*   **Contexto**: Necesitamos transaccionalidad ACID fuerte para el estado de planta y baja latencia para visualización masiva.
*   **Decisión**: **EF Core** para manejar el ciclo de vida del Agregado (Escritura). **Dapper** para consultas SQL crudas sobre ReadModels (Lectura).
*   **Consecuencias**: Máximo control sobre el rendimiento de las Queries y seguridad transaccional absoluta en los Commands.

### **ADR-004: Outbox Pattern Obligatorio**
*   **Contexto**: Evitar el antipatrón de "Dual Writes" (escribir en DB y publicar en un bus en pasos separados que pueden fallar).
*   **Decisión**: Los eventos se persisten en la misma transacción SQL que el estado de la entidad.
*   **Consecuencias**: Consistencia garantizada entre el estado del sistema y los mensajes enviados a otros módulos (SignalR/Jobs).

### **ADR-005: Redis como Cache Derivado**
*   **Contexto**: Se requiere latencia mínima en la obtención de estados volátiles de planta y deduplicación.
*   **Decisión**: Redis se utiliza exclusivamente para almacenamiento efímero (Caché). **Nunca** es la fuente de verdad.
*   **Consecuencias**: Si Redis cae, el sistema se reconstruye desde la DB sin pérdida de integridad de datos.

### **ADR-006: Un Command = Un Aggregate Root**
*   **Contexto**: Transacciones que abarcan múltiples agregados causan deadlocks industriales y violaciones de límites de consistencia.
*   **Decisión**: Cada comando solo puede mutar un único Agregado. Cambios colaterales deben ser eventuales vía eventos.
*   **Consecuencias**: Sencillez en el manejo de concurrencia y límites claros de dominio.

### **ADR-007: Projections vía Jobs (SLO de Latencia)**
*   **Contexto**: Cálculos como OEE o disponibilidad son costosos para ser ejecutados *on-the-fly* en la API.
*   **Decisión**: Los Workers asíncronos procesan eventos y actualizan tablas de **ReadModels** materializados para proteger el SLO (< 200ms).
*   **Consecuencias**: Las Queries de dashboard son simples `SELECT *`, reduciendo la carga del servidor de API.

### **ADR-008: SignalR Reactivo Post-Commit**
*   **Contexto**: El usuario necesita feedback en tiempo real sin recargar, pero basado en datos confirmados.
*   **Decisión**: SignalR no participa en la transacción; se suscribe a los eventos publicados post-commit en el bus.
*   **Consecuencias**: La UI es reactiva al estado real y persistido del sistema, no a una promesa del servidor.

---

## 7. Enforcement Checklist (Code Review)
- [ ] **Lectura**: ¿Usa Dapper para la lectura complejas? **Si se puede hacer con EF de manera optima se hace**.
- [ ] **Persistencia**: ¿Usa EF Core para escritura?.
- [ ] **Commands**: ¿Es idempotente? ¿Usa `RowVersion` para concurrencia?.
- [ ] **Eventos**: ¿Contiene `CorrelationId` y `CausationId`? ¿Sigue el `eventTime` model?.
- [ ] **Arquitectura**: ¿NetArchTest pasa para este nuevo slice?.


---

## 8. Anti-Patterns Prohibidos (Production-Grade)
| Anti-Pattern | Descripción y Regla de Oro | Impacto |
| :--- | :--- | :--- |
| **Bypass del Dominio** | Modificar la DB directamente (SQL UPDATE) sin pasar por el Aggregate Root. | Ruptura de invariantes y lógica. |
| **Fat Handler** | Incluir lógica de decisión dentro del Handler. **Regla:** El Handler orquesta, el Dominio decide. | Código procedural difícil de testear. |
| **Dual Writes** | Guardar en DB y publicar eventos manualmente fuera del patrón Outbox. | Inconsistencia crítica estado-evento. |
| **Cross-Slice Transaction** | Un solo Handler o transacción modificando múltiples slices o agregados. | Deadlocks e inconsistencia distribuida. |
| **Leaky Multitenancy** | Queries de lectura que no incluyen el filtro explícito y obligatorio por `TenantId`. | Fuga de datos entre clientes de planta. |
| **Silent Failures** | Capturar excepciones y no propagar el `code` de error ni el `correlationId`. | Debugging imposible en producción. |

---

## 9. Presupuesto de Rendimiento (Performance Budgets)
*   **🔹 Qué**: Límites técnicos obligatorios de latencia y capacidad por capa de software.
*   **🔹 Por Qué**: El rendimiento es una característica crítica; un sistema MES lento distorsiona la realidad de la planta.
*   **🔹 Para Qué**: Asegurar el cumplimiento de los SLOs y garantizar una experiencia de usuario fluida en condiciones de alta carga.
*   **🔹 Cómo**: Monitoreando y validando los siguientes umbrales:

| Capa / Operación | Latencia P95 | Rendimiento Esperado |
| :--- | :--- | :--- |
| **API Command (Write)** | < 150ms | 1000 tx/sec |
| **DB Query (Dapper)** | < 50ms | 5000 req/sec |
| **Projection Lag** | < 1s | 100% Event Delivery |
| **Broker Lag** | < 200ms | Zero Message Loss |
| **SignalR Delivery** | < 300ms | < 10k Concurrent Conn |


---

## 11. Observabilidad Accionable y Auto-Healing
*   **🔹 Qué**: Sistema de monitoreo que gatilla acciones correctivas automáticas sin intervención humana inicial.
*   **🔹 Por Qué**: En producción industrial, el tiempo de reacción ante un lag de datos puede significar decisiones erróneas en línea de producción.
*   **🔹 Para Qué**: Garantizar que el sistema degrade su funcionalidad de forma elegante en lugar de entregar datos obsoletos.
*   **🔹 Cómo**: Mediante los siguientes **Circuit Breakers de Negocio**:
    *   **Critical Lag (> 10s)**: Si el `Projection Lag` de OEE supera los 10s, los dashboards muestran un aviso de "Datos en Proceso" y se habilita el bypass de lectura directa a la DB transaccional para pantallas de seguridad.
    *   **Broker Saturation**: Si el broker detecta saturación, se priorizan eventos de tipo `Safety` y `CriticalState` sobre telemetría de rendimiento.

---

## 12. Protocolo de Integración y Colaboración (Dev-Centric)
*   **🔹 Qué**: Conjunto de normas de ingeniería para garantizar que múltiples desarrolladores integren sus features sin conflictos.
*   **🔹 Por Qué**: Sin estándares de integración, el producto final resulta en una colección de módulos incompatibles.
*   **🔹 Para Qué**: Lograr una integración continua (CI) fluida y un despliegue sin regresiones.
*   **🔹 Cómo**: 
    1.  **Gobernanza de Contratos**: Los Integration Events deben definirse en el proyecto `Orion.Shared.Contracts`. Nadie modifica un contrato existente sin un `ADR` de versión.
    2.  **Contrato Único de Error**: Se adopta **RFC 7807 (Problem Details)**. Todo error de API debe incluir `Type`, `Title`, `Status`, `Detail` e `Instance` (con `CorrelationId`).
    3.  **Feature Flags (Toggle)**: Toda feature nueva de un desarrollador debe entrar a la rama `main` apagada mediante un flag. El `DoD` incluye la prueba de integración con el flag activo.
    4.  **Pruebas de Contrato (Pact-like)**: Antes de integrar, el desarrollador que emite un evento debe validar que el esquema coincide con lo que el consumidor espera.
    5.  **Aislamiento de Persistencia**: Cada módulo core posee su propio `DbContext` y sus propias migraciones. Prohibido compartir entidades de EF Core entre diferentes módulos para evitar conflictos de migración.
    6.  **Registro de Servicios Local**: Las dependencias de un Slice se registran en una clase `ServiceRegistration` propia del módulo. El `Host` solo invoca estos métodos de extensión.
    7.  **Versionado URL Obligatorio**: Todo endpoint debe seguir el patrón `/api/v{n}/{slice}/{feature}`. El cambio de versión en un slice no obliga a cambiar la versión de los demás.

---

## 13. 📑 02.C — Especificación Técnica de Implementación (Production-Ready)

### 13.1 🔴 Implementación de Feature (StartOperation)
Este es el estándar de oro para cada caso de uso de escritura.

```csharp
namespace Orion.Application.Features.Orders.StartOperation;

// Command Inmutable con Idempotencia
public record StartOperationCommand(
    Guid OrderId, 
    Guid OperationId, 
    Guid MachineId, 
    string IdempotencyKey) : IRequest<Result<Guid>>;

// Validador Sintáctico (FluentValidation)
public class Validator : AbstractValidator<StartOperationCommand>
{
    public Validator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
        RuleFor(x => x.OperationId).NotEmpty();
        RuleFor(x => x.MachineId).NotEmpty();
        RuleFor(x => x.IdempotencyKey).NotEmpty().MinimumLength(10);
}
}

// Handler Orquestador (Sin Lógica de Negocio)
public class Handler(IOrderRepository repository, IUnitOfWork unitOfWork) 
    : IRequestHandler<StartOperationCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(StartOperationCommand request, CancellationToken ct)
    {
        var order = await repository.GetByIdAsync(request.OrderId, ct);
        if (order == null) return Result.Failure<Guid>(Error.NotFound);

        // El Agregado decide; el Handler solo ejecuta y persiste
        order.StartOperation(request.OperationId, request.MachineId, DateTime.UtcNow);

        await unitOfWork.SaveChangesAsync(ct); 
        return Result.Success(order.Id);
    }
}
```

### 13.2 🔵 Query Real (Read Model con Dapper)
```csharp
namespace Orion.Application.Features.Orders.GetDashboard;

public record GetOrdersDashboardQuery(Guid TenantId, string Status) : IRequest<IEnumerable<OrderDto>>;

public class Handler(IDbConnection connection) : IRequestHandler<GetOrdersDashboardQuery, IEnumerable<OrderDto>>
{
    public async Task<IEnumerable<OrderDto>> Handle(GetOrdersDashboardQuery request, CancellationToken ct)
    {
        const string sql = @"
            SELECT Id, OrderNumber, Status, CurrentMachineId, StartTime 
            FROM OrionRead.OrdersMaterialized 
            WHERE TenantId = @TenantId AND Status = @Status
            ORDER BY StartTime DESC";

        return await connection.QueryAsync<OrderDto>(sql, new { request.TenantId, request.Status });
    }
}
```

### 13.3 🧠 Dominio: Aggregate Root & Invariantes
```csharp
namespace Orion.Domain.Aggregates.OrderAggregate;

public class Order : AggregateRoot
{
    public OrderStatus Status { get; private set; }
    public byte[] RowVersion { get; private set; } 
    private readonly List<OrderOperation> _operations = new();
    
    public void StartOperation(Guid opId, Guid machineId, DateTime startTime)
    {
        // Validación de Invariante Operativa
        if (Status != OrderStatus.Released && Status != OrderStatus.InProgress)
            throw new DomainException("Estado de orden inválido para inicio.");

        var op = _operations.SingleOrDefault(o => o.Id == opId) 
                 ?? throw new DomainException("Operación no encontrada.");

        op.Start(machineId, startTime);
        Status = OrderStatus.InProgress;

        AddDomainEvent(new OperationStartedDomainEvent(this.Id, opId, machineId, startTime));
    }
}
```

### 13.4 📦 Outbox Pattern: Esquema SQL
```sql
CREATE TABLE Orion.OutboxMessages (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    Type NVARCHAR(255) NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    OccurredAt DATETIME2 NOT NULL,
    ProcessedAt DATETIME2 NULL,
    Error NVARCHAR(MAX) NULL,
    Retries INT DEFAULT 0,
    CorrelationId UNIQUEIDENTIFIER NOT NULL,
    CausationId UNIQUEIDENTIFIER NOT NULL
);
CREATE INDEX IX_Outbox_Unprocessed ON Orion.OutboxMessages (OccurredAt) WHERE ProcessedAt IS NULL;
```

### 13.5 ⚙️ Pipeline Behaviors (Transaction & Validation)
```csharp
public class TransactionBehavior<TRequest, TResponse>(IUnitOfWork uow) 
    : IPipelineBehavior<TRequest, TResponse>
{
    public async Task<TResponse> Handle(TRequest req, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        if (req is not ICommand) return await next();

        using var transaction = await uow.BeginTransactionAsync(ct);
        var response = await next();
        await uow.CommitAsync(ct);
        return response;
    }
}
```

### 13.6 🧪 Testing Strategy: Arquitectura
```csharp
[Fact]
public void Domain_Should_Not_Have_Dependency_On_Infrastructure()
{
    var result = Types.InAssembly(typeof(Order).Assembly)
        .ShouldNot().HaveDependencyOn("Orion.Infrastructure")
        .GetResult();
    Assert.True(result.IsSuccessful);
}
```

---

## 14. Principio Rector del Proyecto ORION
> **"La estructura del código existe para proteger activamente las invariantes del dominio industrial. La arquitectura gestiona el fallo como una invariante más; si un proceso no es atómico, trazable e idempotente, el sistema no es apto para producción."**