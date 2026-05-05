using MediatR;
using Orion.Domain.Common;
using System;
using System.Collections.Generic;

namespace Orion.Api.Features.Commands.Plants.UpdatePlantFeatures;

public record UpdatePlantFeaturesCommand(
    Guid PlantId,
    List<string> FeatureIds) : IRequest<Result<Unit>>;
