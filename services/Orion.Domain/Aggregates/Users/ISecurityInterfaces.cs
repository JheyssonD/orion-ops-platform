namespace Orion.Domain.Aggregates.Users;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}

public interface IJwtProvider
{
    string Generate(User user, IEnumerable<string> permissions);
}
