# 📑 01. Visión y Filosofía del Proyecto ORION

---

## 1. Propósito del Sistema (Business Layer)

### 🔹 Qué

**ORION** es una plataforma **MES (Manufacturing Execution System)** orientada a la **orquestación, monitoreo y optimización de la producción industrial en tiempo real**, basada en eventos.

### 🔹 Por Qué

Los MES tradicionales sufren de **data drift** debido a:

* entradas manuales
* sincronizaciones tardías
* modelos basados en estado mutable

ORION elimina este problema modelando la realidad como **eventos inmutables con trazabilidad total**.

### 🔹 Para Qué

* Eliminar captura manual en planta
* Garantizar trazabilidad por unidad y operación
* Detectar y reaccionar a **GAPs operativos en tiempo casi real**
* Calcular OEE de forma **determinista y auditable**

### 🔹 Cómo

Mediante un modelo:

*   **Event-Driven First**
*   **CQRS (Separación Lógica en Phase 1, preparada para Física en Phase 3)**
*   **Outbox Pattern obligatorio**
*   **Procesamiento asíncrono para analítica**

> ⚠️ El incumplimiento de estos principios invalida el sistema para uso industrial.

---

## 2. Definición de Éxito (Business SLOs)

| Métrica            | Objetivo | Definición                                   |
| :----------------- | :------- | :------------------------------------------- |
| Data Drift         | < 0.1%   | Diferencia entre producción física y digital |
| Actionable Latency | < 5s     | Evento → reacción visible                    |
| OEE Precision      | ±0.5%    | Reproducibilidad del cálculo                 |
| Audit Readiness    | 100%     | Reconstrucción histórica completa            |

---

## 3. Lenguaje Ubicuo (Obligatorio)

### 🔹 Regla dura

Este lenguaje es **vinculante** para:

* Código
* Base de datos
* API
* UI
* Eventos

### 🔹 Enforcement

* ❌ Traducciones inconsistentes → **rechazo en code review**
* ❌ Sinónimos no definidos → **error de dominio**

> El lenguaje ubicuo es parte del modelo, no documentación.

---

## 4. Principios Rectores (Axiomas del Sistema)

Estos principios son **no negociables**:

### 4.1 Event-Driven First

La fuente de verdad es el **evento**, no el estado persistido.

---

### 4.2 Idempotencia Garantizada

Todo comando debe poder ejecutarse múltiples veces sin efectos colaterales.

---

### 4.3 Traceability by Design

Todo cambio debe incluir:

* `CorrelationId`
* `CausationId`

Sin esto → el evento es inválido.

---

### 4.4 Determinismo

Mismos inputs → mismos outputs.

Se prohíbe cualquier fuente de no determinismo no controlado.

---

### 4.5 Single Source of Truth

El estado válido existe únicamente dentro del:

👉 **Aggregate Root**

---

### 4.6 CQRS Estricto

Separación absoluta entre:

* Escritura (consistencia)
* Lectura (performance)

---

### 4.7 Event-Time Dominance

Para métricas industriales:

👉 **eventTime > processedTime**

Esto rige OEE y GAPs.

---

### 4.8 Asynchronous First (Analítica)

Todo cálculo pesado (OEE, GAPs, dashboards):

❌ Prohibido en request
✅ Obligatorio en procesamiento asíncrono

---

## 5. Reglas Obligatorias (Technical Enforcement)

---

### 🔹 Determinismo

**Prohibido:**

* `DateTime.Now` → usar `IClock`
* `Guid.NewGuid()` sin control
* llamadas externas sin idempotencia

---

### 🔹 Single Source of Truth

**Prohibido:**

* SQL directo para mutaciones
* lógica en Handlers o Queries

---

### 🔹 CQRS

* Commands → EF Core (ACID)
* Queries → Dapper (ReadModel)

**Queries nunca mutan estado**

---

### 🔹 Idempotencia

Todo Command debe:

* recibir `IdempotencyKey`
* ser deduplicable
* devolver mismo resultado en replay

---

### 🔹 Trazabilidad

Obligatorio en cada operación:

* `CorrelationId`
* `CausationId`

---

### 🔹 Event Time

Todo evento debe incluir:

* `eventTime`
* `processedTime`
* `computedTime` (en proyecciones)

---

### 🔹 Multitenancy

Toda operación debe incluir:

* `TenantId`

Sin excepción.

---

## 6. Principio de Eficiencia de Costos (Nuevo · Obligatorio)

Este es el ajuste clave que te faltaba.

### 🔹 Qué

El sistema debe ser **operable sin costo en fase inicial**.

### 🔹 Cómo

Se define una estrategia **cost-aware**:

| Componente     | Estrategia Inicial           |
| -------------- | ---------------------------- |
| DB             | SQL Server Express / LocalDB |
| Cache          | Redis local (Docker)         |
| Broker         | Outbox polling (sin Kafka)   |
| Storage        | FileSystem local             |
| Observabilidad | OpenTelemetry + Jaeger local |

---

### 🔹 Regla dura

> ❌ Ningún componente es obligatorio si genera costo inicial
> ✅ Todo componente debe tener modo local equivalente

---

### 🔹 Evolución

El sistema debe poder migrar a:

* Cloud managed DB
* Kafka / Event Bus
* Object Storage

**sin reescritura de dominio**

---

## 7. Dependencias Normativas entre Capítulos

Relaciones obligatorias:

* **Cap 02** → Arquitectura implementa CQRS + Outbox
* **Cap 03** → Dominio define invariantes
* **Cap 04** → Persistencia garantiza atomicidad
* **Cap 05** → API garantiza idempotencia
* **Cap 06** → Métricas usan eventTime
* **Cap 07** → Seguridad aplica TenantId
* **Cap 08** → Observabilidad garantiza trazabilidad E2E

> ❌ Inconsistencia entre capítulos = DME inválido

---

## 8. Validación de Cumplimiento (Checklist Auditable)

El sistema es válido solo si:

* [ ] Lenguaje ubicuo consistente en todo el sistema
* [ ] No existe lógica fuera del dominio
* [ ] Todos los comandos son idempotentes
* [ ] No se usa tiempo no controlado
* [ ] No existen mutaciones fuera del Aggregate
* [ ] Todos los eventos tienen trazabilidad completa
* [ ] OEE se basa en `eventTime`
* [ ] Todas las queries filtran por `TenantId`
* [ ] El sistema puede ejecutarse sin costo en entorno local
* [ ] Los SLOs son medibles vía telemetría

---

## 9. Principio Rector Final

> **“ORION no modela estados, modela la realidad operativa como eventos trazables, deterministas e idempotentes.
> La arquitectura no es una elección técnica, es un mecanismo de defensa contra la inconsistencia industrial.”**