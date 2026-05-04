using MediatR;
using Orion.Domain.Aggregates.Users;
using Orion.Domain.Common;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Auth.Login;

public record LoginCommand(string Email, string Password) : IRequest<Result<string>>;

public class LoginHandler : IRequestHandler<LoginCommand, Result<string>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtProvider _jwtProvider;

    public LoginHandler(
        IUserRepository userRepository, 
        IPasswordHasher passwordHasher, 
        IJwtProvider jwtProvider)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
    }

    public async Task<Result<string>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailCrossTenantAsync(request.Email);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Result<string>.Failure(new Error("Auth.InvalidCredentials", "Invalid email or password."));
        }

        // For now, empty permissions as we don't have the full RBAC implemented in DB
        var token = _jwtProvider.Generate(user, new List<string>());

        return Result<string>.Success(token);
    }
}
