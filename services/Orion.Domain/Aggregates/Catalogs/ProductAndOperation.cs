using Orion.Domain.Common;
using System;

namespace Orion.Domain.Aggregates.Catalogs;

public class Product : BaseEntity
{
    private Product(Guid id, Guid PlantId, string name, string sku) 
        : base(id, PlantId)
    {
        Name = name;
        Sku = sku;
    }

    private Product() { }

    public string Name { get; private set; } = null!;
    public string Sku { get; private set; } = null!;

    public static Product Create(Guid PlantId, string name, string sku)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre del producto no puede estar vacío.", nameof(name));
        
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("El SKU del producto no puede estar vacío.", nameof(sku));

        return new Product(Guid.NewGuid(), PlantId, name, sku);
    }
}

public class Operation : BaseEntity
{
    private Operation(Guid id, Guid PlantId, string name, string code, double standardTimeInMinutes) 
        : base(id, PlantId)
    {
        Name = name;
        Code = code;
        StandardTimeInMinutes = standardTimeInMinutes;
    }

    private Operation() { }

    public string Name { get; private set; } = null!;
    public string Code { get; private set; } = null!;
    public double StandardTimeInMinutes { get; private set; }

    public static Operation Create(Guid PlantId, string name, string code, double standardTimeInMinutes)
    {
        return new Operation(Guid.NewGuid(), PlantId, name, code, standardTimeInMinutes);
    }
}
