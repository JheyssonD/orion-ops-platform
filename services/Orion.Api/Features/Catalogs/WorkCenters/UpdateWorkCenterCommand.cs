using MediatR;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Catalogs.WorkCenters;

public record UpdateWorkCenterCommand(Guid Id, string Name, string Description) : IRequest<Result>;

public class UpdateWorkCenterHandler : IRequestHandler<UpdateWorkCenterCommand, Result>
{
    private readonly OrionDbContext _context;

    public UpdateWorkCenterHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(UpdateWorkCenterCommand request, CancellationToken cancellationToken)
    {
        var workCenter = await _context.WorkCenters
            .FirstOrDefaultAsync(w => w.Id == request.Id && w.PlantId == _context.CurrentPlantId, cancellationToken);

        if (workCenter == null)
            return Result.Failure(new Error("WorkCenter.NotFound", "El centro de trabajo no existe o no pertenece a esta planta."));

        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure(new Error("WorkCenter.InvalidName", "El nombre del centro de trabajo es requerido."));

        workCenter.Update(request.Name, request.Description);

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
