using Orion.Domain.Common;
using System;

namespace Orion.Domain.Aggregates.Catalogs;

public class WorkCenter : BaseEntity
{
    private WorkCenter(Guid id, Guid PlantId, string name, string? description) 
        : base(id, PlantId)
    {
        Name = name;
        Description = description;
    }

    private WorkCenter() { }

    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }

    public static WorkCenter Create(Guid PlantId, string name, string? description = null)
    {
        return new WorkCenter(Guid.NewGuid(), PlantId, name, description);
    }

    public void Update(string name, string? description)
    {
        Name = name;
        Description = description;
    }
}

public class Machine : BaseEntity
{
    private Machine(Guid id, Guid PlantId, string name, string code, Guid workCenterId) 
        : base(id, PlantId)
    {
        Name = name;
        Code = code;
        WorkCenterId = workCenterId;
    }

    private Machine() { }

    public string Name { get; private set; } = null!;
    public string Code { get; private set; } = null!;
    public Guid WorkCenterId { get; private set; }
    
    public WorkCenter WorkCenter { get; private set; } = null!;

    public static Machine Create(Guid PlantId, string name, string code, Guid workCenterId)
    {
        return new Machine(Guid.NewGuid(), PlantId, name, code, workCenterId);
    }
}

public class Shift : BaseEntity
{
    private Shift(
        Guid id, 
        Guid PlantId, 
        string name, 
        TimeSpan startTime, 
        TimeSpan endTime,
        bool mon, bool tue, bool wed, bool thu, bool fri, bool sat, bool sun) 
        : base(id, PlantId)
    {
        Name = name;
        StartTime = startTime;
        EndTime = endTime;
        Monday = mon; Tuesday = tue; Wednesday = wed; Thursday = thu; Friday = fri; Saturday = sat; Sunday = sun;
    }

    private Shift() { }

    public string Name { get; private set; } = null!;
    public TimeSpan StartTime { get; private set; }
    public TimeSpan EndTime { get; private set; }
    public bool Monday { get; private set; }
    public bool Tuesday { get; private set; }
    public bool Wednesday { get; private set; }
    public bool Thursday { get; private set; }
    public bool Friday { get; private set; }
    public bool Saturday { get; private set; }
    public bool Sunday { get; private set; }

    public static Shift Create(
        Guid PlantId, 
        string name, 
        TimeSpan startTime, 
        TimeSpan endTime,
        bool mon = true, bool tue = true, bool wed = true, bool thu = true, bool fri = true, bool sat = false, bool sun = false)
    {
        return new Shift(Guid.NewGuid(), PlantId, name, startTime, endTime, mon, tue, wed, thu, fri, sat, sun);
    }
}
