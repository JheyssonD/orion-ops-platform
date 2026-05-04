using Orion.Domain.Common;
using System;
using System.Collections.Generic;

namespace Orion.Domain.Aggregates.Routing;

public class Process : AggregateRoot
{
    private readonly List<ProcessVersion> _versions = new();

    private Process(Guid id, Guid tenantId, string name, string code) 
        : base(id, tenantId)
    {
        Name = name;
        Code = code;
    }

    private Process() { }

    public string Name { get; private set; } = null!;
    public string Code { get; private set; } = null!;
    public IReadOnlyCollection<ProcessVersion> Versions => _versions.AsReadOnly();

    public static Process Create(Guid tenantId, string name, string code)
    {
        return new Process(Guid.NewGuid(), tenantId, name, code);
    }

    public ProcessVersion AddVersion(int versionNumber, string? description = null)
    {
        // Deactivate current active version if exists
        foreach (var v in _versions)
        {
            v.Deactivate();
        }

        var version = ProcessVersion.Create(TenantId, Id, versionNumber, description);
        _versions.Add(version);
        return version;
    }
}

public class ProcessVersion : BaseEntity
{
    private readonly List<ProcessStep> _steps = new();

    private ProcessVersion(Guid id, Guid tenantId, Guid processId, int versionNumber, string? description) 
        : base(id, tenantId)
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

    public static ProcessVersion Create(Guid tenantId, Guid processId, int versionNumber, string? description = null)
    {
        return new ProcessVersion(Guid.NewGuid(), tenantId, processId, versionNumber, description);
    }

    public void AddStep(int sequence, Guid operationId, Guid workCenterId, double standardTime)
    {
        var step = ProcessStep.Create(TenantId, Id, sequence, operationId, workCenterId, standardTime);
        _steps.Add(step);
    }

    public void Deactivate() => IsActive = false;
}

public class ProcessStep : BaseEntity
{
    private ProcessStep(Guid id, Guid tenantId, Guid processVersionId, int sequence, Guid operationId, Guid workCenterId, double standardTime) 
        : base(id, tenantId)
    {
        ProcessVersionId = processVersionId;
        Sequence = sequence;
        OperationId = operationId;
        WorkCenterId = workCenterId;
        StandardTime = standardTime;
    }

    private ProcessStep() { }

    public Guid ProcessVersionId { get; private set; }
    public int Sequence { get; private set; }
    public Guid OperationId { get; private set; }
    public Guid WorkCenterId { get; private set; }
    public double StandardTime { get; private set; }

    public static ProcessStep Create(Guid tenantId, Guid processVersionId, int sequence, Guid operationId, Guid workCenterId, double standardTime)
    {
        return new ProcessStep(Guid.NewGuid(), tenantId, processVersionId, sequence, operationId, workCenterId, standardTime);
    }
}
