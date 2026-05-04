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

public record UserResponse(
    Guid Id, 
    string Email, 
    string RoleName, 
    string PlantName, 
    bool IsActive);

public class GetUsersHandler : IRequestHandler<GetUsersQuery, Result<List<UserResponse>>>
{
    private readonly OrionDbContext _context;

    public GetUsersHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<UserResponse>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        // For SystemAdmin, the Global Query Filter (Guid.Empty) allows seeing all users.
        // We include both Role and Plant for full context.
        var users = await _context.Users
            .Include(u => u.Role)
            .Include(u => u.Plant)
            .OrderBy(u => u.Email)
            .Select(u => new UserResponse(
                u.Id, 
                u.Email, 
                u.Role.Name, 
                u.Plant.Name, 
                u.IsActive))
            .ToListAsync(cancellationToken);

        return Result<List<UserResponse>>.Success(users);
    }
}
