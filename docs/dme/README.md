# 📑 Documento Maestro de Ingeniería (DME) — ORION MES
## 🔧 Low-Cost First Edition (Phase 1)

Este directorio constituye la **Constitución Técnica** de la plataforma ORION. No es solo documentación; es una especificación **"Enforcement-Ready"** que rige cada línea de código, decisión de persistencia y flujo de datos del sistema.

---

### 🎯 Visión de Ingeniería
ORION está diseñado bajo el principio de **"Arquitectura Evolutiva"**. La Phase 1 (Low-Cost) elimina la sobrecarga de infraestructura (Kafka, Redis, Managed DBs) para permitir un despliegue de **costo cero**, sin comprometer las invariantes industriales que permitirán escalar a la Phase 3 (Industrial-Grade) sin reescribir el dominio.

---

### 🧬 Axiomas del Sistema (No Negociables)
Todo desarrollo en ORION debe cumplir con:
1.  **Event-Driven Atomic Integrity**: El cambio de estado y el evento de Outbox deben persistirse en la misma transacción ACID.
2.  **Strict Multitenancy**: Aislamiento total por `TenantId` en cada query, comando y evento.
3.  **Deterministic Domain**: Uso obligatorio de `IClock` y prohibición de lógica de negocio fuera del `Aggregate Root`.
4.  **Idempotency by Design**: Todo comando crítico debe ser deduplicable y reproducible sin efectos secundarios.

---

### 🗂️ Índice de Capítulos (Constitución Técnica)

| # | Capítulo | Foco Principal |
| :--- | :--- | :--- |
| 01 | [Visión y Filosofía](file:///d:/Repositories/orion-ops-platform/docs/dme/01-vision-y-filosofia.md) | Principios rectores, SLOs y Glosario Obligatorio. |
| 02 | [Arquitectura y Directorios](file:///d:/Repositories/orion-ops-platform/docs/dme/02-arquitectura-y-directorios.md) | Modular Monolith, VSA y estructura física de archivos. |
| 03 | [Diseño del Dominio](file:///d:/Repositories/orion-ops-platform/docs/dme/03-diseno-del-dominio.md) | Agregados, FSM de Órdenes e Invariantes matemáticas. |
| 04 | [Persistencia Híbrida](file:///d:/Repositories/orion-ops-platform/docs/dme/04-persistencia-hibrida.md) | Outbox Pattern, Unit of Work y consistencia SQL. |
| 05 | [Especificación de Comportamiento](file:///d:/Repositories/orion-ops-platform/docs/dme/05-especificacion-sds.md) | Contratos de API, Idempotencia y Estándar de Errores. |
| 06 | [Modelado de Métricas y OEE](file:///d:/Repositories/orion-ops-platform/docs/dme/06-metricas-oee.md) | Motor matemático, Triple Timestamp y Bucketing. |
| 07 | [Seguridad y Multitenancy](file:///d:/Repositories/orion-ops-platform/docs/dme/07-seguridad-y-multitenancy.md) | Aislamiento de Tenant, Policies y Auditoría. |
| 08 | [Observabilidad y Telemetría](file:///d:/Repositories/orion-ops-platform/docs/dme/08-observabilidad-y-telemetría-distribuida.md) | Trazabilidad vía CorrelationId y Logs Estructurados. |
| 09 | [Procesamiento Asíncrono](file:///d:/Repositories/orion-ops-platform/docs/dme/09-procesamiento-asíncrono-y-background-jobs.md) | BackgroundServices, Outbox Processor y Consistencia Eventual. |
| 10 | [Plan de Ejecución](file:///d:/Repositories/orion-ops-platform/docs/dme/10-plan-de-ejecucion-fases.md) | Roadmap de fases, entregables y mitigación de riesgos. |
| 11 | [Testing Strategy](file:///d:/Repositories/orion-ops-platform/docs/dme/11-testing-strategy.md) | Gobernanza automática, NetArchTest y DoD. |
| 12 | [Resiliencia y Fallos](file:///d:/Repositories/orion-ops-platform/docs/dme/12-resiliencia-y-manejo-de-fallos.md) | Retries, Circuit Breakers y Recuperación. |
| 13 | [Integración IIoT](file:///d:/Repositories/orion-ops-platform/docs/dme/13-estandar-de-integracion-iiot.md) | Protocolos de máquina, Edge Gateways y Resiliencia de datos. |
| 14 | [Infraestructura y Despliegue](file:///d:/Repositories/orion-ops-platform/docs/dme/14-infraestructura-y-despliegue.md) | Runtime, Docker, SQL Express y Pipelines CI/CD. |
| 15 | [Arquitectura del Frontend](file:///d:/Repositories/orion-ops-platform/docs/dme/15-arquitectura-del-frontend.md) | Estándar UI/UX Industrial, Signals y Smart Polling. |

---

### 🛠️ Guía de Uso para el Desarrollador
1.  **Lectura Normativa**: Antes de implementar una feature, lee los capítulos 03, 04 y 05.
2.  **Code Review**: Ningún PR se aprueba si viola una "Regla Dura" o un "Anti-pattern" definido en estos documentos.
3.  **Evolución**: Si una decisión técnica contradice el DME, se debe proponer un **ADR (Architecture Decision Record)** antes de modificar el documento.

> **"ORION no modela estados, modela la realidad operativa como eventos trazables, deterministas e idempotentes."**
