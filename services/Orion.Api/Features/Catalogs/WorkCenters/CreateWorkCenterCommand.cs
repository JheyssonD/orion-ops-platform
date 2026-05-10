using MediatR;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Catalogs;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Catalogs.WorkCenters;

public record CreateWorkCenterCommand(string Name, string? Description) : IRequest<Result<Guid>>;

public class CreateWorkCenterHandler : IRequestHandler<CreateWorkCenterCommand, Result<Guid>>
{
    private readonly OrionDbContext _context;

    public CreateWorkCenterHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateWorkCenterCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<Guid>.Failure(new Error("Catalog.InvalidName", "El nombre del centro de trabajo es requerido."));

        // Duplicate check
        var isDuplicate = await _context.WorkCenters.AnyAsync(w => w.Name == request.Name && w.PlantId == _context.CurrentPlantId, cancellationToken);
        if (isDuplicate)
            return Result<Guid>.Failure(new Error("Catalog.DuplicateWorkCenter", "Ya existe un centro de trabajo con este nombre."));

        var workCenter = WorkCenter.Create(_context.CurrentPlantId, request.Name, request.Description);

        _context.WorkCenters.Add(workCenter);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(workCenter.Id);
    }
}
