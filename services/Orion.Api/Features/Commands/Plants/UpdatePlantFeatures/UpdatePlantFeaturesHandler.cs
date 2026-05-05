using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Plants;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Commands.Plants.UpdatePlantFeatures;

public class UpdatePlantFeaturesHandler : IRequestHandler<UpdatePlantFeaturesCommand, Result<Unit>>
{
    private readonly OrionDbContext _context;
    private readonly IPlantProvider _plantProvider;

    public UpdatePlantFeaturesHandler(OrionDbContext context, IPlantProvider plantProvider)
    {
        _context = context;
        _plantProvider = plantProvider;
    }

    public async Task<Result<Unit>> Handle(UpdatePlantFeaturesCommand command, CancellationToken cancellationToken)
    {
        // 1. Security Check: Only SystemAdmin (Guid.Empty) can provision features
        if (_plantProvider.PlantId != System.Guid.Empty)
        {
            return Result<Unit>.Failure(new Error(
                "Plant.UnauthorizedFeatureUpdate", 
                "Only system administrators can provision plant features."));
        }

        // 2. Load Plant and its Features separately (Ensures robust tracking in all providers)
        var plant = await _context.Plants
            .IgnoreQueryFilters() 
            .FirstOrDefaultAsync(p => p.Id == command.PlantId, cancellationToken);

        if (plant == null)
        {
            return Result<Unit>.Failure(new Error("Plant.NotFound", "The plant does not exist."));
        }

        // 3. Atomic Replacement of Features
        // We load existing features and remove them to ensure a clean state
        var existingFeatures = await _context.PlantFeatures
            .IgnoreQueryFilters()
            .Where(f => f.PlantId == command.PlantId)
            .ToListAsync(cancellationToken);

        _context.PlantFeatures.RemoveRange(existingFeatures);

        // Add new requested features
        var newFeatures = command.FeatureIds.Select(featureId => 
            PlantFeature.Create(command.PlantId, featureId));

        await _context.PlantFeatures.AddRangeAsync(newFeatures, cancellationToken);

        // 4. Save Changes
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Unit>.Success(Unit.Value);
    }
}
