using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Abstractions;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Catalogs.Products;

public record ProductDto(Guid Id, string Name, string Sku);

public record GetProductsQuery() : IRequest<Result<List<ProductDto>>>;

public class GetProductsHandler : IRequestHandler<GetProductsQuery, Result<List<ProductDto>>>
{
    private readonly OrionDbContext _context;
    private readonly IPlantProvider _plantProvider;

    public GetProductsHandler(OrionDbContext context, IPlantProvider plantProvider)
    {
        _context = context;
        _plantProvider = plantProvider;
    }

    public async Task<Result<List<ProductDto>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var plantId = _plantProvider.PlantId;

        var products = await _context.Products
            .Where(p => p.PlantId == plantId)
            .OrderBy(p => p.Name)
            .Select(p => new ProductDto(p.Id, p.Name, p.Sku))
            .ToListAsync(cancellationToken);

        return Result<List<ProductDto>>.Success(products);
    }
}
