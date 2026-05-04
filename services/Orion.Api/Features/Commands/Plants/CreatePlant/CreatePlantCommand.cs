using Orion.Domain.Common;
using System.Collections.Generic;

namespace Orion.Api.Features.Commands.Plants.CreatePlant;

public record CreatePlantCommand(
    string Name,
    string Identifier,
    List<string> InitialFeatures) : IRequest<Result<Guid>>;

// Nota: IRequest es una interfaz de MediatR o similar, pero para simplificar 
// seguiremos el patrón de VSA del DME con una interfaz local si no está instalado MediatR.
public interface IRequest<TResponse> { }
