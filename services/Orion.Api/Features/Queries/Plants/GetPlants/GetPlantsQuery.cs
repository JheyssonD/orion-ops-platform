using MediatR;
using Orion.Domain.Common;
using System;
using System.Collections.Generic;

namespace Orion.Api.Features.Queries.Plants.GetPlants;

public record GetPlantsQuery() : IRequest<Result<List<PlantResponse>>>;

public record PlantResponse(
    Guid Id,
    string Name,
    string Identifier,
    bool IsActive,
    List<string> Features);
