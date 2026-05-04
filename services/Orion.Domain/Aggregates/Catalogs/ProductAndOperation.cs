using Orion.Domain.Common;
using System;

namespace Orion.Domain.Aggregates.Catalogs;

public class Product : BaseEntity
{
    private Product(Guid id, Guid tenantId, string name, string sku) 
        : base(id, tenantId)
    {
        Name = name;
        Sku = sku;
    }

    private Product() { }

    public string Name { get; private set; } = null!;
    public string Sku { get; private set; } = null!;

    public static Product Create(Guid tenantId, string name, string sku)
    {
        return new Product(Guid.NewGuid(), tenantId, name, sku);
    }
}

public class Operation : BaseEntity
{
    private Operation(Guid id, Guid tenantId, string name, string code, double standardTimeInMinutes) 
        : base(id, tenantId)
    {
        Name = name;
        Code = code;
        StandardTimeInMinutes = standardTimeInMinutes;
    }

    private Operation() { }

    public string Name { get; private set; } = null!;
    public string Code { get; private set; } = null!;
    public double StandardTimeInMinutes { get; private set; }

    public static Operation Create(Guid tenantId, string name, string code, double standardTimeInMinutes)
    {
        return new Operation(Guid.NewGuid(), tenantId, name, code, standardTimeInMinutes);
    }
}
