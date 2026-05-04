using Orion.Domain.Common;
using System;

namespace Orion.Domain.Aggregates.Production;

public class DefectCode : BaseEntity
{
    private DefectCode(Guid id, Guid PlantId, string name, string code, string? category) 
        : base(id, PlantId)
    {
        Name = name;
        Code = code;
        Category = category;
    }

    private DefectCode() { }

    public string Name { get; private set; } = null!;
    public string Code { get; private set; } = null!;
    public string? Category { get; private set; }

    public static DefectCode Create(Guid PlantId, string name, string code, string? category = null)
    {
        return new DefectCode(Guid.NewGuid(), PlantId, name, code, category);
    }
}

public class ScrapReport : BaseEntity
{
    private ScrapReport(Guid id, Guid PlantId, Guid orderOperationId, Guid defectCodeId, double quantity, string? notes) 
        : base(id, PlantId)
    {
        OrderOperationId = orderOperationId;
        DefectCodeId = defectCodeId;
        Quantity = quantity;
        Notes = notes;
    }

    private ScrapReport() { }

    public Guid OrderOperationId { get; private set; }
    public Guid DefectCodeId { get; private set; }
    public double Quantity { get; private set; }
    public string? Notes { get; private set; }

    public static ScrapReport Create(Guid PlantId, Guid orderOperationId, Guid defectCodeId, double quantity, string? notes = null)
    {
        if (quantity <= 0) throw new ArgumentException("Scrap quantity must be greater than zero.");
        return new ScrapReport(Guid.NewGuid(), PlantId, orderOperationId, defectCodeId, quantity, notes);
    }
}
