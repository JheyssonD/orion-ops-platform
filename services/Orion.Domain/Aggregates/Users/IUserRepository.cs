using Orion.Domain.Aggregates.Users;
using System.Threading.Tasks;

namespace Orion.Domain.Aggregates.Users;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByEmailCrossTenantAsync(string email);
    Task AddAsync(User user);
}
