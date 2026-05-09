using MediatR;
using Orion.Domain.Aggregates.Catalogs;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Catalogs.Products;

public record CreateProductCommand(string Name, string Sku) : IRequest<Result<Guid>>;

public class CreateProductHandler : IRequestHandler<CreateProductCommand, Result<Guid>>
{
    private readonly OrionDbContext _context;

    public CreateProductHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<Guid>.Failure(new Error("Catalog.InvalidName", "El nombre del producto es requerido."));

        if (string.IsNullOrWhiteSpace(request.Sku))
            return Result<Guid>.Failure(new Error("Catalog.InvalidSku", "El SKU del producto es requerido."));

        var product = Product.Create(_context.CurrentPlantId, request.Name, request.Sku);

        await _context.Products.AddAsync(product, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(product.Id);
    }
}
