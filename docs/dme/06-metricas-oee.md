# 📑 06. Modelado de Métricas y OEE (Low-Cost First Edition)

---

## 1. Definición Formal de OEE (SE MANTIENE)

El núcleo matemático **no se toca**:

OEE = A \times P \times Q

Componentes:

A = \frac{Operating\ Time}{Planned\ Production\ Time}

P = \frac{Ideal\ Cycle\ Time \times Total\ Count}{Operating\ Time}

Q = \frac{Good\ Count}{Total\ Count}

---

### 🔹 Regla crítica (igual)

```text
OEE NO se promedia, se recalcula
```

---

## 2. Modelo de Tiempo (SIMPLIFICADO)

---

### 🔹 Qué cambia

| Industrial                | Low Cost   |
| ------------------------- | ---------- |
| Triple timestamp completo | ⚠️ parcial |
| procesamiento distribuido | ❌          |

---

### 🔹 Modelo real

```text
eventTime     → obligatorio
processedTime → opcional (debug)
computedTime  → opcional
```

---

### 🔹 Regla

```text
eventTime sigue siendo la única fuente para cálculo
```

---

## 3. Segmentación Temporal (SE MANTIENE, PERO SIMPLE)

---

### 🔹 Granularidades

✔ hora (principal)
✔ día (agregado)

---

### 🔥 Eliminado por ahora

❌ minuto (muy costoso sin streaming)
❌ turnos dinámicos complejos

---

### 🔹 Regla

```text
Bucket por eventTime (igual que industrial)
```

---

## 4. Modelo de Cálculo (AJUSTADO)

---

### 🔹 Qué cambia

| Industrial              | Low Cost   |
| ----------------------- | ---------- |
| Event sourcing completo | ❌          |
| Replay formal           | ❌          |
| reconstrucción total    | ⚠️ parcial |

---

### 🔹 Estrategia

```text
Eventos recientes → cálculo dinámico
Snapshots → cache persistente (misma DB)
```

---

### 🔹 Regla práctica

```text
NO recalculas todo el histórico siempre
SOLO recalculas el bucket afectado
```

---

## 5. Máquina de Estados (SE MANTIENE)

Esto es dominio puro → NO se toca.

✔ Running
✔ Idle
✔ Down
✔ Setup
✔ Blocked

---

### 🔹 Regla crítica

```text
Solo Running produce output
```

---

## 6. Late Arrivals (SIMPLIFICADO)

---

### 🔹 Política

| Retraso  | Acción            |
| -------- | ----------------- |
| ≤ 15 min | recalcular inline |
| > 15 min | marcar Dirty      |

---

### 🔹 Implementación real

```text
Event llega
  ↓
Recalcular bucket directamente (mismo proceso)
  ↓
Actualizar snapshot
```

---

### 🔥 Cambio clave

❌ No hay pipeline async complejo
❌ No hay cola ni consumer

👉 Todo ocurre dentro del monolito

---

## 7. Out-of-Order Events (MINIMAL)

---

### 🔹 Qué cambia

| Industrial              | Low Cost |
| ----------------------- | -------- |
| buffer + reorder window | ❌        |
| streaming control       | ❌        |

---

### 🔹 Estrategia

```text
Ordenar por eventTime en query/cálculo
```

---

### 🔹 Regla

```text
Nunca confíes en arrival order
```

---

## 8. Modelo de GAP (SE MANTIENE)

No depende de infraestructura → se conserva igual.

---

### 🔹 Regla

```text
1 operación = máximo 1 GAP activo
```

---

## 9. Modelo de Datos (MISMA DB)

---

### 🔹 Qué cambia

| Industrial       | Low Cost |
| ---------------- | -------- |
| Read DB separada | ❌        |
| OrionRead schema | ❌        |

---

### 🔹 Tabla

```sql
CREATE TABLE OeeSnapshots (
    Id UNIQUEIDENTIFIER,
    WorkCenterId UNIQUEIDENTIFIER,

    BucketStart DATETIME2,
    BucketEnd DATETIME2,

    Availability DECIMAL(5,4),
    Performance DECIMAL(5,4),
    Quality DECIMAL(5,4),
    Oee DECIMAL(5,4),

    IsDirty BIT DEFAULT 0,
    ComputedAtUtc DATETIME2
);
```

---

### 🔹 Regla

```text
Vive en la misma DB del dominio
```

---

## 10. Estrategia de Cálculo (HÍBRIDA)

---

### 🔹 Qué cambia

| Industrial | Low Cost |
| ---------- | -------- |
| Solo jobs  | ❌        |
| streaming  | ❌        |

---

### 🔹 Estrategia real

```text
Pequeño volumen → cálculo inline (request)
Volumen alto → BackgroundService
```

---

### 🔹 Ejemplo

```csharp
if (events.Count < threshold)
{
    CalculateInline();
}
else
{
    EnqueueBackgroundCalculation();
}
```

---

### 🔥 Insight clave

👉 Esto evita crear jobs desde el día 1

---

## 11. Reproducibilidad (LIMITADA PERO VÁLIDA)

---

### 🔹 Qué cambia

| Industrial      | Low Cost |
| --------------- | -------- |
| replay completo | ❌        |
| event archive   | ❌        |

---

### 🔹 Qué sí tienes

✔ eventos persistidos
✔ snapshots recalculables

---

### 🔹 Regla

```text
Puedes recalcular ventanas recientes, no todo el histórico
```

---

## 12. Precisión (SE MANTIENE)

✔ 4 decimales interno
✔ 2 en UI

---

## 13. Anti-Patterns (SIGUEN IGUAL)

No cambian porque son matemáticos, no infra.

---

## 14. Enforcement Checklist (Ajustado)

* [ ] cálculo basado en eventos
* [ ] uso de eventTime
* [ ] snapshots en misma DB
* [ ] recalculo por bucket
* [ ] manejo básico de late events
* [ ] sin pipelines complejos
* [ ] sin infra externa

---

## 15. Principio Rector (Low Cost)

> **“La precisión matemática no depende de la infraestructura.”**

---

## 16. Resultado Final

Con esta versión tienes:

✔ Modelo matemático intacto
✔ Implementación simple (monolito real)
✔ Sin jobs distribuidos
✔ Sin streaming
✔ Sin infra adicional
✔ Preparado para evolucionar a tiempo real
