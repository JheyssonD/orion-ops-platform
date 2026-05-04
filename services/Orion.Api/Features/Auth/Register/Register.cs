using MediatR;
using Orion.Domain.Aggregates.Users;
using Orion.Domain.Common;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Auth.Register;

public record RegisterCommand(string Email, string Password, Guid TenantId) : IRequest<Result<Guid>>;

public class RegisterHandler : IRequestHandler<RegisterCommand, Result<Guid>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<Guid>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await _userRepository.GetByEmailAsync(request.Email) is not null)
        {
            return Result<Guid>.Failure(new Error("User.EmailAlreadyExists", "A user with this email already exists."));
        }

        var passwordHash = _passwordHasher.Hash(request.Password);
        
        // For now, we use a fixed Role ID as we don't have the roles in DB
        var user = User.Create(request.Email, passwordHash, request.TenantId, Guid.Empty);

        await _userRepository.AddAsync(user);

        return Result<Guid>.Success(user.Id);
    }
}
