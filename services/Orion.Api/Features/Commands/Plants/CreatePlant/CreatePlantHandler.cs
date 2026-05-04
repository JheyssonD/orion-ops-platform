using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Aggregates.Plants;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Commands.Plants.CreatePlant;

public class CreatePlantHandler : IRequestHandler<CreatePlantCommand, Result<Guid>>
{
    private readonly OrionDbContext _context;

    public CreatePlantHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreatePlantCommand command, CancellationToken cancellationToken)
    {
        // 1. Validations
        if (string.IsNullOrWhiteSpace(command.Name))
            return Result<Guid>.Failure(new Error("Plant.NameRequired", "Name is required."));

        if (string.IsNullOrWhiteSpace(command.Identifier))
            return Result<Guid>.Failure(new Error("Plant.IdentifierRequired", "Identifier is required."));

        // 2. Check Uniqueness
        var exists = await _context.Plants
            .AnyAsync(p => p.Identifier == command.Identifier, cancellationToken);

        if (exists)
            return Result<Guid>.Failure(new Error("Plant.DuplicateIdentifier", $"Plant with identifier '{command.Identifier}' already exists."));

        // 3. Create Domain Aggregate
        var plant = Plant.Create(command.Name, command.Identifier);

        // 4. Add Initial Features
        foreach (var featureId in command.InitialFeatures)
        {
            plant.AddFeature(featureId);
        }

        // 5. Persist
        _context.Plants.Add(plant);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(plant.Id);
    }
}
