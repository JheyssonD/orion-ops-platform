using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Users;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Users.CreateUser;

public class CreateUserHandler : IRequestHandler<CreateUserCommand, Result<Guid>>
{
    private readonly OrionDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IPlantProvider _plantProvider;

    public CreateUserHandler(
        OrionDbContext context, 
        IPasswordHasher passwordHasher, 
        IPlantProvider plantProvider)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _plantProvider = plantProvider;
    }

    public async Task<Result<Guid>> Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        // 1. Security Check: Plant Isolation
        var currentPlantId = _plantProvider.PlantId;
        
        // If not SystemAdmin (Guid.Empty) and trying to create in a different plant
        if (currentPlantId != Guid.Empty && currentPlantId != command.PlantId)
        {
            return Result<Guid>.Failure(new Error(
                "User.UnauthorizedPlantAccess", 
                "You are not authorized to create users for this plant."));
        }

        // 2. Validation: Duplicate Email
        var exists = await _context.Users
            .AnyAsync(u => u.Email == command.Email, cancellationToken);

        if (exists)
        {
            return Result<Guid>.Failure(new Error(
                "User.DuplicateEmail", 
                "A user with this email already exists."));
        }

        // 3. Create Domain Aggregate
        var passwordHash = _passwordHasher.Hash(command.Password);
        var user = User.Create(
            command.Email, 
            passwordHash, 
            command.PlantId, 
            command.RoleId);

        // 4. Persist
        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(user.Id);
    }
}
