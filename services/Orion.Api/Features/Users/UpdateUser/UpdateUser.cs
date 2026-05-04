using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Users.UpdateUser;

public record UpdateUserCommand(Guid Id, Guid RoleId, bool IsActive) : IRequest<Result>;

public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, Result>
{
    private readonly OrionDbContext _context;

    public UpdateUserHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

        if (user is null)
        {
            return Result.Failure(new Error("User.NotFound", "User not found or access denied."));
        }

        user.UpdateRole(request.RoleId);
        
        if (request.IsActive) user.Activate(); 
        else user.Deactivate();

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
