using Microsoft.EntityFrameworkCore;
using Orion.Domain.Aggregates.Users;
using System.Threading.Tasks;

namespace Orion.Infrastructure.Persistence;

public class EfUserRepository : IUserRepository
{
    private readonly OrionDbContext _context;

    public EfUserRepository(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> GetByEmailCrossTenantAsync(string email)
    {
        return await _context.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }
}
