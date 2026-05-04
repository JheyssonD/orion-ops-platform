using MediatR;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Routing;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Routing;

public record CreateProcessCommand(
    string Name, 
    string Code, 
    List<CreateProcessStepRequest> Steps) : IRequest<Result<Guid>>;

public record CreateProcessStepRequest(
    int Sequence, 
    Guid OperationId, 
    Guid WorkCenterId, 
    double StandardTime);

public class CreateProcessHandler : IRequestHandler<CreateProcessCommand, Result<Guid>>
{
    private readonly OrionDbContext _context;
    private readonly ITenantProvider _tenantProvider;

    public CreateProcessHandler(OrionDbContext context, ITenantProvider tenantProvider)
    {
        _context = context;
        _tenantProvider = tenantProvider;
    }

    public async Task<Result<Guid>> Handle(CreateProcessCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantProvider.TenantId;
        
        var process = Process.Create(tenantId, request.Name, request.Code);
        
        // Version 1
        var version = process.AddVersion(1, "Versión inicial");
        
        foreach (var step in request.Steps)
        {
            version.AddStep(step.Sequence, step.OperationId, step.WorkCenterId, step.StandardTime);
        }

        await _context.Processes.AddAsync(process, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(process.Id);
    }
}
