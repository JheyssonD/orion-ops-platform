# 📑 Modelado de Métricas y OEE

## 1. Métricas de OEE (Rendimiento y Calidad)
Se modelan a nivel de **`OrderOperation`**, no de `Order`.

### 🔹 Estructura del Modelo
```csharp
public class OrderOperation
{
    public double TargetQuantity { get; private set; }
    public double ProducedQuantity { get; private set; }
    public double ScrapQuantity { get; private set; }
    public double StandardCycleTime { get; private set; }
}
```

### 🔹 El Por Qué
El OEE no es homogéneo en toda la orden: cada operación puede tener distinta velocidad, distinta merma y distinto cuello de botella. Si se pone en `Order`, se pierde granularidad y se distorsiona el rendimiento.

### 🔹 Reglas Adicionales
* `ProducedQuantity >= ScrapQuantity`.
* No se puede completar la operación si `ProducedQuantity == 0`.

---

## 2. Definición Operacional de Métricas (OEE)

$$OEE = \text{Disponibilidad} \times \text{Rendimiento} \times \text{Calidad}$$

* **Disponibilidad:**
$$\text{Disponibilidad} = \frac{\text{Tiempo Planificado} - \sum \text{Duración GAPs de Tiempo}}{\text{Tiempo Planificado}}$$
* **Rendimiento:** Agregado de operaciones críticas (cuello de botella o todas).
* **Calidad:**
$$\text{Calidad} = \frac{\sum \text{Unidades Buenas}}{\sum \text{Unidades Totales}}$$

### 🔹 Prorrateo de Ventanas Temporales
Si un GAP inicia a las 13:50 y termina a las 14:10, y el turno cambia a las 14:00:
$$\text{Downtime}_{\text{Ventana}} = \max(0, \min(End, t_1) - \max(Start, t_0))$$
* **Turno A:** Se le asignan 10 min de Downtime.
* **Turno B:** Se le asignan 10 min de Downtime.

## 3. Estrategia de Cálculo

- OEE se calcula en background (Job: OeeCalculator)
- Frecuencia: cada 1 min
- Resultado persistido en tabla OeeSnapshots

## 4. Modelo

OeeSnapshots
- Id
- TenantId
- WorkCenterId
- WindowStart
- WindowEnd
- Availability
- Performance
- Quality