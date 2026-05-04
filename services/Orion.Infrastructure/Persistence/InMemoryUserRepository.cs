using Orion.Domain.Aggregates.Users;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace Orion.Infrastructure.Persistence;

public class InMemoryUserRepository : IUserRepository
{
    private static readonly ConcurrentDictionary<string, User> _users = new();

    public Task<User?> GetByEmailAsync(string email)
    {
        _users.TryGetValue(email, out var user);
        return Task.FromResult(user);
    }

    public Task AddAsync(User user)
    {
        _users.TryAdd(user.Email, user);
        return Task.CompletedTask;
    }
}
