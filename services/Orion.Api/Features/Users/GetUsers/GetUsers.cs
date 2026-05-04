using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Users.GetUsers;

public record GetUsersQuery() : IRequest<Result<List<UserResponse>>>;

public record UserResponse(Guid Id, string Email, string RoleName, bool IsActive);

public class GetUsersHandler : IRequestHandler<GetUsersQuery, Result<List<UserResponse>>>
{
    private readonly OrionDbContext _context;

    public GetUsersHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<UserResponse>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        // Global Query Filter already applies TenantId and IsActive (unless we want to see inactive ones)
        var users = await _context.Users
            .Include(u => u.Role)
            .Select(u => new UserResponse(u.Id, u.Email, u.Role.Name, u.IsActive))
            .ToListAsync(cancellationToken);

        return Result<List<UserResponse>>.Success(users);
    }
}
