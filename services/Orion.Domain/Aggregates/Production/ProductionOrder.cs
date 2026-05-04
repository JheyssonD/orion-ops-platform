using Orion.Domain.Aggregates.Routing;
using Orion.Domain.Common;
using System;
using System.Collections.Generic;

namespace Orion.Domain.Aggregates.Production;

public enum OrderState
{
    Planned = 0,
    Released = 1,
    InProgress = 2,
    Completed = 3,
    Cancelled = 4
}

public class ProductionOrder : AggregateRoot
{
    private readonly List<OrderOperation> _operations = new();

    private ProductionOrder(
        Guid id, 
        Guid tenantId, 
        string orderNumber, 
        Guid productId, 
        double targetQuantity, 
        DateTime scheduledStartDate) 
        : base(id, tenantId)
    {
        OrderNumber = orderNumber;
        ProductId = productId;
        TargetQuantity = targetQuantity;
        ScheduledStartDate = scheduledStartDate;
        State = OrderState.Planned;
    }

    private ProductionOrder() { }

    public string OrderNumber { get; private set; } = null!;
    public Guid ProductId { get; private set; }
    public double TargetQuantity { get; private set; }
    public DateTime ScheduledStartDate { get; private set; }
    public OrderState State { get; private set; }
    public IReadOnlyCollection<OrderOperation> Operations => _operations.AsReadOnly();

    public static ProductionOrder Create(
        Guid tenantId, 
        string orderNumber, 
        Guid productId, 
        double targetQuantity, 
        DateTime scheduledStartDate)
    {
        if (targetQuantity <= 0) throw new ArgumentException("Quantity must be greater than zero.");
        
        return new ProductionOrder(Guid.NewGuid(), tenantId, orderNumber, productId, targetQuantity, scheduledStartDate);
    }

    public void ExplodeRoute(ProcessVersion routeVersion)
    {
        if (State != OrderState.Planned) 
            throw new InvalidOperationException("Route can only be exploded for Planned orders.");

        _operations.Clear();

        foreach (var step in routeVersion.Steps)
        {
            var op = OrderOperation.Create(
                TenantId, 
                Id, 
                step.Sequence, 
                step.OperationId, 
                step.WorkCenterId, 
                step.StandardTime);
            
            _operations.Add(op);
        }
    }

    public void Release()
    {
        if (State != OrderState.Planned) 
            throw new InvalidOperationException("Only Planned orders can be released.");
        
        State = OrderState.Released;
    }

    public void StartOperation(Guid operationId)
    {
        var op = _operations.FirstOrDefault(o => o.Id == operationId);
        if (op is null) throw new ArgumentException("Operation not found.");

        // Check sequence
        var previousOps = _operations.Where(o => o.Sequence < op.Sequence);
        if (previousOps.Any(o => o.Status != OperationStatus.Completed && o.Status != OperationStatus.Skipped))
        {
            throw new InvalidOperationException("Cannot start operation. Previous operations are not completed.");
        }

        op.Start();

        if (State == OrderState.Released)
        {
            State = OrderState.InProgress;
        }
    }

    public void CompleteOperation(Guid operationId, double quantityOk, List<(Guid DefectId, double Qty, string? Notes)> scrapItems)
    {
        var op = _operations.FirstOrDefault(o => o.Id == operationId);
        if (op is null) throw new ArgumentException("Operation not found.");

        op.Complete(quantityOk, scrapItems);

        // If last operation, complete order
        if (_operations.All(o => o.Status == OperationStatus.Completed || o.Status == OperationStatus.Skipped))
        {
            State = OrderState.Completed;
        }
    }
}

public class OrderOperation : BaseEntity
{
    private readonly List<ScrapReport> _scrapReports = new();

    private OrderOperation(
        Guid id, 
        Guid tenantId, 
        Guid productionOrderId, 
        int sequence, 
        Guid operationId, 
        Guid workCenterId, 
        double standardTime) 
        : base(id, tenantId)
    {
        ProductionOrderId = productionOrderId;
        Sequence = sequence;
        OperationId = operationId;
        WorkCenterId = workCenterId;
        StandardTime = standardTime;
        Status = OperationStatus.Pending;
    }

    private OrderOperation() { }

    public Guid ProductionOrderId { get; private set; }
    public int Sequence { get; private set; }
    public Guid OperationId { get; private set; }
    public Guid WorkCenterId { get; private set; }
    public double StandardTime { get; private set; }
    public OperationStatus Status { get; private set; }
    public DateTime? ActualStartTime { get; private set; }
    public DateTime? ActualEndTime { get; private set; }
    public double QuantityOk { get; private set; }
    public double QuantityScrap { get; private set; }
    public IReadOnlyCollection<ScrapReport> ScrapReports => _scrapReports.AsReadOnly();

    public static OrderOperation Create(
        Guid tenantId, 
        Guid productionOrderId, 
        int sequence, 
        Guid operationId, 
        Guid workCenterId, 
        double standardTime)
    {
        return new OrderOperation(Guid.NewGuid(), tenantId, productionOrderId, sequence, operationId, workCenterId, standardTime);
    }

    public void Start()
    {
        if (Status != OperationStatus.Pending) throw new InvalidOperationException("Operation already started or completed.");
        Status = OperationStatus.InProgress;
        ActualStartTime = DateTime.UtcNow;
    }

    public void Complete(double quantityOk, List<(Guid DefectId, double Qty, string? Notes)> scrapItems)
    {
        if (Status != OperationStatus.InProgress) throw new InvalidOperationException("Operation must be in progress to complete.");
        
        QuantityOk = quantityOk;
        _scrapReports.Clear();

        foreach (var scrap in scrapItems)
        {
            var report = ScrapReport.Create(TenantId, Id, scrap.DefectId, scrap.Qty, scrap.Notes);
            _scrapReports.Add(report);
            QuantityScrap += scrap.Qty;
        }

        Status = OperationStatus.Completed;
        ActualEndTime = DateTime.UtcNow;
    }
}

public enum OperationStatus
{
    Pending = 0,
    InProgress = 1,
    Completed = 2,
    Skipped = 3
}
