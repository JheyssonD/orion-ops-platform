using MediatR;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Catalogs.WorkCenters;

public record DeleteWorkCenterCommand(Guid Id) : IRequest<Result>;

public class DeleteWorkCenterHandler : IRequestHandler<DeleteWorkCenterCommand, Result>
{
    private readonly OrionDbContext _context;

    public DeleteWorkCenterHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(DeleteWorkCenterCommand request, CancellationToken cancellationToken)
    {
        var workCenter = await _context.WorkCenters
            .FirstOrDefaultAsync(w => w.Id == request.Id && w.PlantId == _context.CurrentPlantId, cancellationToken);

        if (workCenter == null)
            return Result.Failure(new Error("WorkCenter.NotFound", "El centro de trabajo no existe o no pertenece a esta planta."));

        // Check if there are machines associated
        var hasMachines = await _context.Machines.AnyAsync(m => m.WorkCenterId == request.Id, cancellationToken);
        if (hasMachines)
            return Result.Failure(new Error("WorkCenter.HasMachines", "No se puede eliminar un centro de trabajo que tiene máquinas asociadas."));

        _context.WorkCenters.Remove(workCenter);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
