# 📑 10. Plan de Ejecución Técnico (Low Cost Edition)

---

## 1. Principio Fundamental

> **“Primero consistencia y dominio, luego métricas, finalmente optimización.”**

---

## 2. Estrategia General de Ejecución

### 🔹 Enfoque

```text
Vertical + Incremental + Validado
```

👉 Cada fase entrega valor funcional real
👉 Cada fase es testeable (Cap 09)
👉 Cada fase evita dependencias futuras complejas

---

## 3. Fases de Implementación (Ajustadas a Low Cost)

---

## 🟢 Fase 1 — Foundations (Core Architecture)

### 🎯 Objetivo

Construir la base **correcta y extensible** sin sobreingeniería.

---

### 🔹 Incluye

* Clean Architecture + Vertical Slice
* EF Core (única DB)
* Aggregate Root (`Order`)
* Invariantes del dominio
* `IClock` (tiempo determinista)
* Multitenancy (`TenantId`)
* Idempotencia (tabla SQL)
* Outbox (persistencia)
* BackgroundService (base)

---

### 🔹 Entregables

| Entregable       | Criterio de aceptación            |
| ---------------- | --------------------------------- |
| API base         | Compila + estructura limpia       |
| Dominio Order    | invariantes cubiertas con tests   |
| Outbox funcional | eventos persistidos correctamente |

---

### 🔹 Riesgos

| Riesgo                | Mitigación          |
| --------------------- | ------------------- |
| mal diseño de dominio | tests + invariantes |
| sobreingeniería       | mantener monolito   |

---

---

## 🟢 Fase 2 — Order Execution (MVP Funcional)

### 🎯 Objetivo

Sistema operando flujo real de producción.

---

### 🔹 Incluye

* Commands:

  * StartOperation
  * CompleteOperation
  * FailOperation
* Handlers + validaciones
* Domain Events
* Outbox Processor activo
* Proyección básica (misma DB)
* Endpoints API v1

---

### 🔹 Entregables

| Entregable           | Criterio                   |
| -------------------- | -------------------------- |
| Flujo completo order | Start → Complete funcional |
| API estable          | contratos versionados      |
| Proyección básica    | dashboard mínimo funcional |

---

### 🔹 Riesgos

| Riesgo               | Mitigación          |
| -------------------- | ------------------- |
| duplicación comandos | idempotencia        |
| inconsistencias      | invariantes + tests |

---

---

## 🟡 Fase 3 — Métricas & OEE (Valor de Negocio)

### 🎯 Objetivo

Agregar inteligencia operacional.

---

### 🔹 Incluye

* Modelo OEE (A, P, Q)
* Snapshots (`OeeSnapshots`)
* Background jobs para cálculo
* Manejo de late events (simplificado)
* Bucketing por hora

---

### 🔹 Estrategia Low Cost

```text
Dataset pequeño → cálculo inline
Dataset grande → BackgroundService
```

---

### 🔹 Entregables

| Entregable    | Criterio        |
| ------------- | --------------- |
| OEE funcional | reproducible    |
| Snapshots     | consistentes    |
| Dashboard OEE | consulta rápida |

---

### 🔹 Riesgos

| Riesgo            | Mitigación               |
| ----------------- | ------------------------ |
| cálculos lentos   | mover a background       |
| drift de métricas | recalcular desde eventos |

---

---

## 🟡 Fase 4 — Observabilidad Básica

### 🎯 Objetivo

Poder entender el sistema en producción.

---

### 🔹 Incluye

* Logging estructurado (Serilog)
* CorrelationId (middleware)
* logs de:

  * commands
  * outbox
  * jobs
* métricas simples (manuales o logs)

---

### 🔹 Entregables

| Entregable       | Criterio                       |
| ---------------- | ------------------------------ |
| logs trazables   | cada flujo tiene CorrelationId |
| debugging viable | errores reproducibles          |

---

### 🔹 Riesgos

| Riesgo                | Mitigación         |
| --------------------- | ------------------ |
| falta de trazabilidad | logs estructurados |

---

---

## 🔵 Fase 5 — Optimización Inicial

### 🎯 Objetivo

Evitar degradación sin agregar infraestructura.

---

### 🔹 Incluye

* índices SQL (TenantId, fechas)
* optimización de queries
* control de batch en Outbox
* polling inteligente

---

### 🔹 Entregables

| Entregable     | Criterio    |
| -------------- | ----------- |
| queries <100ms | validado    |
| outbox estable | sin backlog |

---

### 🔹 Riesgos

| Riesgo        | Mitigación      |
| ------------- | --------------- |
| saturación DB | batch + índices |

---

---

## 🔴 Fase 6 — Preparación para Escala (SIN implementar)

### 🎯 Objetivo

Dejar el sistema listo para evolucionar.

---

### 🔹 Se define (pero NO se implementa)

* separación Read DB
* Redis (cache + idempotencia)
* SignalR (realtime)
* workers externos
* broker (Kafka/Rabbit)

---

### 🔹 Entregable

```text
Documentación + puntos de extensión claros
```

---

---

## 4. Secuencia Real de Ejecución

```text
F1 → F2 → F3 → F4 → F5 → F6
```

---

### 🔹 Regla crítica

```text
No avanzar de fase sin pasar tests (Cap 09)
```

---

## 5. Dependencias entre Fases

| Fase | Depende de |
| ---- | ---------- |
| F2   | F1         |
| F3   | F2         |
| F4   | F2         |
| F5   | F3 + F4    |

---

## 6. Criterios de Done (Global)

Una fase se considera completa si:

* ✔ funcionalidad operativa
* ✔ tests pasando
* ✔ logs implementados
* ✔ sin deuda crítica

---

## 7. Anti-Patterns Prohibidos

| Anti-pattern              | Impacto                 |
| ------------------------- | ----------------------- |
| saltar fases              | deuda técnica           |
| optimizar antes de tiempo | complejidad innecesaria |
| introducir infra temprano | costo sin valor         |
| no testear por fase       | bugs acumulativos       |

---

## 8. Métricas de Progreso

| Métrica           | Objetivo             |
| ----------------- | -------------------- |
| % tests passing   | 100%                 |
| endpoints activos | crecimiento por fase |
| errores runtime   | ↓ progresivo         |

---

## 9. Principio Rector

> **“Construye lo mínimo necesario, pero con la calidad suficiente para no rehacerlo.”**

---

## 10. Resultado

Con este plan tienes:

* ✔ roadmap ejecutable real
* ✔ alineación con low cost
* ✔ base sólida sin sobreingeniería
* ✔ crecimiento progresivo controlado
* ✔ arquitectura lista para escalar