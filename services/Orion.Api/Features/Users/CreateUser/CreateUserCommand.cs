using MediatR;
using Orion.Domain.Common;
using System;

namespace Orion.Api.Features.Users.CreateUser;

public record CreateUserCommand(
    string Email,
    string Password,
    Guid PlantId,
    Guid RoleId) : IRequest<Result<Guid>>;
