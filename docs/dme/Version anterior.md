Esta versión final del documento **02. Arquitectura de Software y Estructura de Directorios** ha sido blindada para recuperar la profundidad técnica, la narrativa operativa y el rigor de gobernanza que exige una plataforma industrial de misión crítica. Se han reintegrado los flujos secuenciales, las definiciones de infraestructura y los registros de decisión omitidos para asegurar que el sistema sea **auditable y resiliente**.

---

# 📑 02. Arquitectura de Software y Estructura de Directorios (Industrial-Grade)

## 1. Patrón Arquitectónico: Modular Monolith + VSA + CQRS
*   **🔹 Qué**: Un Monolito Modular organizado por **Vertical Slices** con separación física absoluta de modelos de lectura y escritura (**CQRS**).
*   **🔹 Por Qué**: Las arquitecturas de capas tradicionales dispersan la lógica, facilitando el acoplamiento accidental. El CQRS físico evita que las necesidades de visualización contaminen las reglas de integridad.
*   **🔹 Para Qué**: Maximizar la cohesión operativa y permitir que cada funcionalidad evolucione independientemente.
*   **🔹 Cómo**: Implementando cada caso de uso como una "rebanada" autónoma que contiene su flujo *end-to-end*.
*   **🔹 Consistencia**: El sistema garantiza **consistencia fuerte** en el Write Model (transacciones ACID) y **consistencia eventual** en el Read Model (proyecciones asíncronas).

---

## 2. Estructura Maestro de Directorios (Detalle Total)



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
│   │   │   │   │   ├── Gaps/
│   │   │   │   │   └── WorkCenters/
│   │   │   │   │
│   │   │   │   ├── Queries/           # 🔵 READ MODEL (Projections)
│   │   │   │   │   ├── OrdersDashboard/
│   │   │   │   │   ├── HourlyProductionDashboard/
│   │   │   │   │   ├── OeeDashboard/
│   │   │   │   │   └── GapMonitoringDashboard/
│   │   │   │   │
│   │   │   │   └── Shared/            # ⚠️ SOLO Middleware y Behaviors.
│   │   │   │                          # Prohibida lógica de dominio.
│   │   ├── Orion.Domain/              # DDD (Aggregates & Invariants)
│   │   ├── Orion.Infrastructure/      # Implementaciones Técnicas
│   │   │   ├── Persistence/
│   │   │   │   ├── Write/             # EF Core (Transactional)
│   │   │   │   └── Read/              # Dapper & ReadModels
│   │   │   ├── Messaging/
│   │   │   │   ├── Outbox/            # Outbox Message Relay
│   │   │   │   └── Integration/       # Integration Event Contracts
│   │   │   ├── Redis/                 # Cache & Deduplication Store
│   │   │   └── Observability/         # OpenTelemetry
│   │   └── Orion.Tests/               # Cobertura > 90%
│   │
│   ├── jobs/                          # Background Workers
│   │   └── Orion.Jobs/
│   │       ├── GapDetector/           # Monitoreo reactivo
│   │       ├── OeeCalculator/         # Procesamiento de métricas
│   │       └── Projections/           # Construcción de ReadModels
│   ├── realtime/                      # SignalR Hubs (UI Reactiva)
│   ├── gateway/                       # BFF / Seguridad Edge
│   └── shared/                        # Kernel compartido
```

---

## 3. Flujo Operativo de Eventos (End-to-End)



Para garantizar la integridad y el onboarding del equipo, se define la secuencia única de ejecución:
1.  **Command**: El operario/sistema emite un comando al `Handler`.
2.  **Domain Execution**: El `Aggregate Root` valida invariantes y genera un `Domain Event` interno.
3.  **Atomic Transaction**: El `Unit of Work` persiste el estado del negocio y el mensaje de `Outbox` en un commit atómico.
4.  **Relay**: El `Outbox Dispatcher` lee el mensaje y lo publica en el `Broker` de mensajería.
5.  **Consumption**: Los suscriptores (Jobs, Realtime, External) procesan el evento de forma asíncrona para actualizar dashboards o gatillar acciones secundarias.

---

## 4. Definición del Unit of Work y Persistencia

El **Unit of Work** es gestionado por el `DbContext` de EF Core a través de un **MediatR Pipeline Behavior**.
Durante la ejecución de `SaveChangesAsync()`:
1.  **Collection**: Se recolectan todos los `Domain Events` acumulados en las entidades del agregado.
2.  **Transformation**: Se mapean los eventos internos a `Integration Events` (contratos públicos).
3.  **Persistence**: Se insertan las filas en la tabla `Outbox` dentro del contexto transaccional actual.
4.  **Atomic Commit**: Se ejecuta la transacción en SQL Server, garantizando que el estado y el evento se guarden o fallen juntos.

---

## 5. Política de Versionado Industrial de Eventos

*   **Inmutabilidad**: Los eventos existentes no se modifican bajo ninguna circunstancia.
*   **Versionado**: Todo cambio disruptivo (*breaking change*) requiere la creación de una nueva versión (ej: `MachineStarted.v2`).
*   **Compatibilidad**: Los consumidores deben estar preparados para soportar múltiples versiones del mismo evento durante periodos de migración o *replay* de históricos.

---

## 6. Tipos y Responsabilidades de Consumidores

| Tipo de Consumidor | Responsabilidad Técnica | Consistencia |
| :--- | :--- | :--- |
| **Projection Consumers** | Construir y actualizar `ReadModels` materializados en la DB de lectura. | Eventual |
| **Realtime Consumers** | Notificar cambios de estado a la UI mediante SignalR Hubs. | Inmediata (UI) |
| **Integration Consumers** | Notificar cambios a sistemas externos o disparar flujos en otros módulos. | Eventual |

---

## 7. 📑 ADR Extendidos (Architecture Decision Records)

*   **ADR-001 al ADR-004**: (Modular Monolith, CQRS, EF+Dapper, Outbox).
*   **ADR-005 (Redis como Cache)**: Redis se utiliza exclusivamente para estados volátiles y deduplicación. **Nunca** es fuente primaria de verdad para el negocio.
*   **ADR-007 (Projections vía Jobs)**: Los cálculos pesados de OEE y disponibilidad se delegan a Workers asíncronos para proteger el SLO de latencia de la API (< 200ms).
*   **ADR-008 (SignalR como Consumidor)**: SignalR no participa en la transacción; reacciona a eventos publicados post-commit para garantizar que la UI solo muestre estados confirmados.

---

## 8. Anti-Patterns Prohibidos (Production-Grade)
| Anti-Pattern | Descripción | Impacto |
| :--- | :--- | :--- |
| **Bypass del Dominio** | Modificar DB sin pasar por el Aggregate Root. | Ruptura de invariantes. |
| **Dual Writes** | Publicar eventos fuera del Outbox. | Inconsistencia estado-evento. |
| **Leaky Multitenancy** | Queries sin filtro explícito por `TenantId`. | Fuga de datos entre clientes. |
| **Silent Failures** | Excepciones sin `code` ni `correlationId`. | Debugging imposible en planta. |

---

## 9. Principio Rector del Proyecto ORION
> **"La estructura del código existe para proteger activamente las invariantes del dominio industrial. La arquitectura gestiona el fallo como una invariante más; si un proceso no es atómico, trazable e idempotente, el sistema no es apto para producción."**

¿Consideras que con esta estructura narrativa y técnica ya podemos dar por cerrado el documento de arquitectura para pasar al diseño de detalle del Dominio?