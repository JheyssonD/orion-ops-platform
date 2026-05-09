using Orion.Domain.Common;
using System;
using System.Collections.Generic;

namespace Orion.Domain.Aggregates.Routing;

public class Process : AggregateRoot
{
    private readonly List<ProcessVersion> _versions = new();

    private Process(Guid id, Guid PlantId, string name, string code) 
        : base(id, PlantId)
    {
        Name = name;
        Code = code;
    }

    private Process() { }

    public string Name { get; private set; } = null!;
    public string Code { get; private set; } = null!;
    public IReadOnlyCollection<ProcessVersion> Versions => _versions.AsReadOnly();

    public static Process Create(Guid PlantId, string name, string code)
    {
        return new Process(Guid.NewGuid(), PlantId, name, code);
    }

    public ProcessVersion AddVersion(int versionNumber, string? description = null)
    {
        // Deactivate current active version if exists
        foreach (var v in _versions)
        {
            v.Deactivate();
        }

        var version = ProcessVersion.Create(PlantId, Id, versionNumber, description);
        _versions.Add(version);
        return version;
    }
}

public class ProcessVersion : BaseEntity
{
    private readonly List<ProcessStep> _steps = new();

    private ProcessVersion(Guid id, Guid PlantId, Guid processId, int versionNumber, string? description) 
        : base(id, PlantId)
    {
        ProcessId = processId;
        VersionNumber = versionNumber;
        Description = description;
        IsActive = true; // In this context, Active means "Current"
    }

    private ProcessVersion() { }

    public Guid ProcessId { get; private set; }
    public int VersionNumber { get; private set; }
    public string? Description { get; private set; }
    
    public IReadOnlyCollection<ProcessStep> Steps => _steps.AsReadOnly();

    public static ProcessVersion Create(Guid PlantId, Guid processId, int versionNumber, string? description = null)
    {
        return new ProcessVersion(Guid.NewGuid(), PlantId, processId, versionNumber, description);
    }

    public void AddStep(int sequence, Guid operationId, Guid workCenterId, double standardTime, List<int>? requiredSequences = null, List<int>? blockingSequences = null)
    {
        var step = ProcessStep.Create(PlantId, Id, sequence, operationId, workCenterId, standardTime, requiredSequences, blockingSequences);
        _steps.Add(step);
    }

    public Result Validate()
    {
        // Simple Cycle Detection using DFS
        var adj = new Dictionary<int, List<int>>();
        foreach (var step in _steps)
        {
            adj[step.Sequence] = new List<int>(step.RequiredSequences);
        }

        var visited = new HashSet<int>();
        var stack = new HashSet<int>();

        foreach (var seq in adj.Keys)
        {
            if (HasCycle(seq, adj, visited, stack))
                return Result.Failure(new Error("Routing.CircularDependency", $"Se detectó una dependencia circular que involucra la secuencia {seq}."));
        }

        return Result.Success();
    }

    private bool HasCycle(int u, Dictionary<int, List<int>> adj, HashSet<int> visited, HashSet<int> stack)
    {
        if (stack.Contains(u)) return true;
        if (visited.Contains(u)) return false;

        visited.Add(u);
        stack.Add(u);

        if (adj.ContainsKey(u))
        {
            foreach (var v in adj[u])
            {
                if (HasCycle(v, adj, visited, stack)) return true;
            }
        }

        stack.Remove(u);
        return false;
    }

    public void Deactivate() => IsActive = false;
}

public class ProcessStep : BaseEntity
{
    private readonly List<int> _requiredSequences = new();
    private readonly List<int> _blockingSequences = new();

    private ProcessStep(
        Guid id, 
        Guid PlantId, 
        Guid processVersionId, 
        int sequence, 
        Guid operationId, 
        Guid workCenterId, 
        double standardTime, 
        List<int>? requiredSequences,
        List<int>? blockingSequences) 
        : base(id, PlantId)
    {
        ProcessVersionId = processVersionId;
        Sequence = sequence;
        OperationId = operationId;
        WorkCenterId = workCenterId;
        StandardTime = standardTime;
        if (requiredSequences != null) _requiredSequences.AddRange(requiredSequences);
        if (blockingSequences != null) _blockingSequences.AddRange(blockingSequences);
    }

    private ProcessStep() { }

    public Guid ProcessVersionId { get; private set; }
    public int Sequence { get; private set; }
    public Guid OperationId { get; private set; }
    public Guid WorkCenterId { get; private set; }
    public double StandardTime { get; private set; }
    public IReadOnlyCollection<int> RequiredSequences => _requiredSequences.AsReadOnly();
    public IReadOnlyCollection<int> BlockingSequences => _blockingSequences.AsReadOnly();

    public static ProcessStep Create(
        Guid PlantId, 
        Guid processVersionId, 
        int sequence, 
        Guid operationId, 
        Guid workCenterId, 
        double standardTime, 
        List<int>? requiredSequences = null,
        List<int>? blockingSequences = null)
    {
        return new ProcessStep(Guid.NewGuid(), PlantId, processVersionId, sequence, operationId, workCenterId, standardTime, requiredSequences, blockingSequences);
    }
}
