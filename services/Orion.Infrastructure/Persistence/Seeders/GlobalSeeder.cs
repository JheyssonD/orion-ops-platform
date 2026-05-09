using Microsoft.EntityFrameworkCore;
using Orion.Domain.Aggregates.Users;
using Orion.Domain.Aggregates.Plants;
using Orion.Infrastructure.Persistence;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Orion.Infrastructure.Persistence.Seeders;

public static class GlobalSeeder
{
    public static async Task SeedAsync(OrionDbContext context)
    {
        // Ensure database exists and schema is created
        await context.Database.EnsureCreatedAsync();

        // 1. Create Essential Roles if not exists
        var rolesToSeed = new[]
        {
            new { Id = new Guid("18536f94-118a-4467-856c-0e86b0f27914"), Name = "Operator" },
            new { Id = new Guid("2c5a1f2e-6f8d-4b9a-9e1d-3f5c7a9b1d2e"), Name = "PlantAdmin" },
            new { Id = new Guid("3d9b2e1f-8c7a-4d6b-9e1d-4a8c2b5d6e1f"), Name = "Viewer" },
            new { Id = new Guid("11111111-1111-1111-1111-111111111111"), Name = "SystemAdmin" }
        };

        foreach (var roleData in rolesToSeed)
        {
            if (!await context.Roles.IgnoreQueryFilters().AnyAsync(r => r.Name == roleData.Name))
            {
                await context.Database.ExecuteSqlRawAsync(
                    "INSERT INTO Roles (Id, Name, PlantId, IsActive, CreatedAt) VALUES ({0}, {1}, '00000000-0000-0000-0000-000000000000', 1, GETUTCDATE())",
                    roleData.Id, roleData.Name
                );
                Console.WriteLine($"Role created: {roleData.Name} ({roleData.Id})");
            }
        }
        
        var role = await context.Roles.IgnoreQueryFilters().FirstAsync(r => r.Name == "SystemAdmin");

        // 2. Create Master System Admin User
        var adminEmail = "admin@orion.com";
        var userExists = await context.Users.IgnoreQueryFilters().AnyAsync(u => u.Email == adminEmail);
        if (!userExists)
        {
            // Use BCrypt to generate a valid hash for password123
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("password123");
            var adminId = Guid.NewGuid();
            
            await context.Database.ExecuteSqlRawAsync(
                "INSERT INTO Users (Id, Email, PasswordHash, RoleId, PlantId, IsActive, CreatedAt) VALUES ({0}, {1}, {2}, {3}, NULL, 1, GETUTCDATE())",
                adminId, adminEmail, passwordHash, role.Id
            );
            Console.WriteLine($"Master Admin created: {adminEmail}");
        }

        // 3. Create Plant Admin User for E2E Tests
        var plantAdminRole = await context.Roles.IgnoreQueryFilters().FirstAsync(r => r.Name == "PlantAdmin");
        var plantAdminEmail = "plantadmin@orion.com";
        var plantAdminExists = await context.Users.IgnoreQueryFilters().AnyAsync(u => u.Email == plantAdminEmail);
        if (!plantAdminExists)
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("password123");
            var plantAdminId = Guid.NewGuid();
            
            await context.Database.ExecuteSqlRawAsync(
                "INSERT INTO Users (Id, Email, PasswordHash, RoleId, PlantId, IsActive, CreatedAt) VALUES ({0}, {1}, {2}, {3}, NULL, 1, GETUTCDATE())",
                plantAdminId, plantAdminEmail, passwordHash, plantAdminRole.Id
            );
            Console.WriteLine($"Plant Admin created: {plantAdminEmail}");
        }

        // 4. Create Operator User for E2E Tests
        var operatorRole = await context.Roles.IgnoreQueryFilters().FirstAsync(r => r.Name == "Operator");
        var operatorEmail = "operator@orion.com";
        var operatorExists = await context.Users.IgnoreQueryFilters().AnyAsync(u => u.Email == operatorEmail);
        if (!operatorExists)
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("password123");
            var operatorId = Guid.NewGuid();
            
            await context.Database.ExecuteSqlRawAsync(
                "INSERT INTO Users (Id, Email, PasswordHash, RoleId, PlantId, IsActive, CreatedAt) VALUES ({0}, {1}, {2}, {3}, NULL, 1, GETUTCDATE())",
                operatorId, operatorEmail, passwordHash, operatorRole.Id
            );
            Console.WriteLine($"Operator created: {operatorEmail}");
        }

        // 5. Create Viewer User for E2E Tests
        var viewerRole = await context.Roles.IgnoreQueryFilters().FirstAsync(r => r.Name == "Viewer");
        var viewerEmail = "viewer@orion.com";
        var viewerExists = await context.Users.IgnoreQueryFilters().AnyAsync(u => u.Email == viewerEmail);
        if (!viewerExists)
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("password123");
            var viewerId = Guid.NewGuid();
            
            await context.Database.ExecuteSqlRawAsync(
                "INSERT INTO Users (Id, Email, PasswordHash, RoleId, PlantId, IsActive, CreatedAt) VALUES ({0}, {1}, {2}, {3}, NULL, 1, GETUTCDATE())",
                viewerId, viewerEmail, passwordHash, viewerRole.Id
            );
            Console.WriteLine($"Viewer created: {viewerEmail}");
        }
    }
}
