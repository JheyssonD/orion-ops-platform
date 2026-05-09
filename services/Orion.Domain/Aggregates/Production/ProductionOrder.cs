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
        Guid PlantId, 
        string orderNumber, 
        Guid productId, 
        double targetQuantity, 
        DateTime scheduledStartDate) 
        : base(id, PlantId)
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
        Guid PlantId, 
        string orderNumber, 
        Guid productId, 
        double targetQuantity, 
        DateTime scheduledStartDate)
    {
        if (targetQuantity <= 0) throw new ArgumentException("Quantity must be greater than zero.");
        
        return new ProductionOrder(Guid.NewGuid(), PlantId, orderNumber, productId, targetQuantity, scheduledStartDate);
    }

    public void ExplodeRoute(ProcessVersion routeVersion)
    {
        if (State != OrderState.Planned) 
            throw new InvalidOperationException("Route can only be exploded for Planned orders.");

        _operations.Clear();

        foreach (var step in routeVersion.Steps)
        {
            var op = OrderOperation.Create(
                PlantId, 
                Id, 
                step.Sequence, 
                step.OperationId, 
                step.WorkCenterId, 
                step.StandardTime,
                step.RequiredSequences.ToList(),
                step.BlockingSequences.ToList());
            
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
        if (State != OrderState.Released && State != OrderState.InProgress)
            throw new InvalidOperationException("Cannot start operation. Order must be Released or In Progress.");

        var op = _operations.FirstOrDefault(o => o.Id == operationId);
        if (op is null) throw new ArgumentException("Operation not found.");

        // Dual-Logic Restriction Check
        // 1. Check operations required by this one
        if (op.RequiredSequences.Any())
        {
            var requirements = _operations.Where(o => op.RequiredSequences.Contains(o.Sequence));
            if (requirements.Any(o => o.Status != OperationStatus.Completed && o.Status != OperationStatus.Skipped))
            {
                throw new InvalidOperationException($"Cannot start operation. Required operations {string.Join(",", op.RequiredSequences)} are not completed.");
            }
        }

        // 2. Check operations that have this one as a dependent (Blocking logic)
        var blockers = _operations.Where(o => o.BlockingSequences.Contains(op.Sequence));
        if (blockers.Any(o => o.Status != OperationStatus.Completed && o.Status != OperationStatus.Skipped))
        {
            var blockingSeqs = blockers.Where(o => o.Status != OperationStatus.Completed && o.Status != OperationStatus.Skipped).Select(o => o.Sequence);
            throw new InvalidOperationException($"Cannot start operation. Blocked by operations {string.Join(",", blockingSeqs)}.");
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

    public void Cancel()
    {
        if (State == OrderState.Completed)
            throw new InvalidOperationException("Cannot cancel a completed order.");
        
        State = OrderState.Cancelled;
    }
}

public class OrderOperation : BaseEntity
{
    private readonly List<ScrapReport> _scrapReports = new();

    private readonly List<int> _requiredSequences = new();
    private readonly List<int> _blockingSequences = new();

    private OrderOperation(
        Guid id, 
        Guid PlantId, 
        Guid productionOrderId, 
        int sequence, 
        Guid operationId, 
        Guid workCenterId, 
        double standardTime,
        List<int>? requiredSequences,
        List<int>? blockingSequences) 
        : base(id, PlantId)
    {
        ProductionOrderId = productionOrderId;
        Sequence = sequence;
        OperationId = operationId;
        WorkCenterId = workCenterId;
        StandardTime = standardTime;
        if (requiredSequences != null) _requiredSequences.AddRange(requiredSequences);
        if (blockingSequences != null) _blockingSequences.AddRange(blockingSequences);
        Status = OperationStatus.Pending;
    }

    private OrderOperation() { }

    public Guid ProductionOrderId { get; private set; }
    public int Sequence { get; private set; }
    public Guid OperationId { get; private set; }
    public Guid WorkCenterId { get; private set; }
    public double StandardTime { get; private set; }
    public IReadOnlyCollection<int> RequiredSequences => _requiredSequences.AsReadOnly();
    public IReadOnlyCollection<int> BlockingSequences => _blockingSequences.AsReadOnly();
    public OperationStatus Status { get; private set; }
    public DateTime? ActualStartTime { get; private set; }
    public DateTime? ActualEndTime { get; private set; }
    public double QuantityOk { get; private set; }
    public double QuantityScrap { get; private set; }
    public IReadOnlyCollection<ScrapReport> ScrapReports => _scrapReports.AsReadOnly();

    public static OrderOperation Create(
        Guid PlantId, 
        Guid productionOrderId, 
        int sequence, 
        Guid operationId, 
        Guid workCenterId, 
        double standardTime,
        List<int>? requiredSequences = null,
        List<int>? blockingSequences = null)
    {
        return new OrderOperation(Guid.NewGuid(), PlantId, productionOrderId, sequence, operationId, workCenterId, standardTime, requiredSequences, blockingSequences);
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
            var report = ScrapReport.Create(PlantId, Id, scrap.DefectId, scrap.Qty, scrap.Notes);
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
