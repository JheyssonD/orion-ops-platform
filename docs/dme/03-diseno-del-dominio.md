# 📑 Diseño del Dominio y Versionamiento

## 1. Inmutabilidad de Procesos
### 🔹 El Qué
Sistema donde los procesos operativos (Routings) se versionan en lugar de sobrescribirse.

### 🔹 El Por Qué
Si una orden se fabricó con el "Proceso A", y hoy el proceso cambia al "B", la historia de la orden fabricada debe permanecer ligada al "A" para auditorías de calidad.

### 🔹 El Para Qué
Garantizar la trazabilidad histórica y el cumplimiento de normativas industriales.

### 🔹 El Cómo
Implementando una tabla `Processes` con una bandera `IsLatest` y una relación `RootProcessId`. Al editar, se marca la anterior como `IsLatest = 0` y se inserta la nueva versión.

---

## 2. El Modelo de Dominio: La Orden como Aggregate Root
### 🔹 El Qué
Definición de la entidad `Order` y su transición de estados controlada.

### 🔹 El Por Qué
En un entorno industrial, un error en el estado de una orden (ej. marcar como finalizada una orden que no ha pasado por calidad) genera datos falsos y costos logísticos. La lógica debe estar en la entidad, no en servicios externos.

### 🔹 El Para Qué
Para garantizar la **integridad operativa** y asegurar que cada movimiento en planta siga las reglas de negocio predefinidas.

### 🔹 El Cómo
```csharp
public class Order : AggregateRoot {
    public OrderStatus Status { get; private set; }
    public Guid ProcessId { get; private set; }
    public DateTime? StartDate { get; private set; }
    public List<OrderOperation> Operations { get; private set; } = new();

    public void Release() {
        if (Status != OrderStatus.Draft) 
            throw new DomainException("Solo órdenes en borrador pueden ser liberadas.");
        
        Status = OrderStatus.Released;
        AddDomainEvent(new OrderReleasedEvent(this));
    }

    public void StartOperation(Guid operationId) {
        if (Status == OrderStatus.Released) Status = OrderStatus.InProgress;
        var op = Operations.First(x => x.Id == operationId);
        op.Start();
    }
}
```

---

## 3. Invariantes Globales del Agregado
Para asegurar la integridad, el **Aggregate Root (Order)** debe garantizar estas reglas en cada cambio de estado, sin excepciones:

| # | Invariante | Descripción Técnica |
| :--- | :--- | :--- |
| **I-01** | **Consistencia de Cierre** | `Order.Status == Completed` $\iff \forall Op \in Operations: Status == Finished$. |
| **I-02** | **Aislamiento de GAPs** | $\nexists GAP: EndTime == NULL \land Op.Status \in \{Finished, Failed\}$. |
| **I-03** | **Determinismo de DAG** | `Op.Status == Ready` $\iff \forall Predecessors: Status == Finished$. |
| **I-04** | **Propagación de Fallos** | $\exists Predecessor: Status == Failed \implies Op.Status = Blocked$. |
| **I-05** | **Exclusividad Operativa** | `Op.Status == InProgress` solo si existe un `AssignedUserId` único. |

1. Método completo
public void StartOperation(Guid operationId, Guid userId)
{
    var op = GetOperation(operationId);

    if (op.Status != OperationStatus.Ready)
        throw new BusinessRuleException("Operation not ready");

    if (op.AssignedUserId != null && op.AssignedUserId != userId)
        throw new BusinessRuleException("Operation already assigned");

    op.Start(userId);

    Status = OrderStatus.InProgress;

    AddDomainEvent(new OperationStartedEvent(Id, op.Id));
}
2. Evento
public record OperationStartedEvent(
    Guid OrderId,
    Guid OperationId,
    DateTime OccurredAt
);
