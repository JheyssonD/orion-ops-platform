using MediatR;
using Orion.Domain.Aggregates.Catalogs;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Catalogs.Machines;

public record CreateMachineCommand(string Name, string Code, Guid WorkCenterId) : IRequest<Result<Guid>>;

public class CreateMachineHandler : IRequestHandler<CreateMachineCommand, Result<Guid>>
{
    private readonly OrionDbContext _context;

    public CreateMachineHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateMachineCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<Guid>.Failure(new Error("Catalog.InvalidName", "El nombre de la máquina es requerido."));

        if (string.IsNullOrWhiteSpace(request.Code))
            return Result<Guid>.Failure(new Error("Catalog.InvalidCode", "El código de la máquina es requerido."));

        if (request.WorkCenterId == Guid.Empty)
            return Result<Guid>.Failure(new Error("Catalog.InvalidWorkCenter", "El centro de trabajo es requerido."));

        var machine = Machine.Create(_context.CurrentPlantId, request.Name, request.Code, request.WorkCenterId);

        await _context.Machines.AddAsync(machine, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(machine.Id);
    }
}
