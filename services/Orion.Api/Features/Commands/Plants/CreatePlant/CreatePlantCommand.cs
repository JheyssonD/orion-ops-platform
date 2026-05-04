using MediatR;
using Orion.Domain.Common;
using System;
using System.Collections.Generic;

namespace Orion.Api.Features.Commands.Plants.CreatePlant;

public record CreatePlantCommand(
    string Name,
    string Identifier,
    List<string> InitialFeatures) : IRequest<Result<Guid>>;
