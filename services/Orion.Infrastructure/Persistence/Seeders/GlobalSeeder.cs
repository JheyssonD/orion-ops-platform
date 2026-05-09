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
        
        // 2. Create Default Plant for E2E Tests
        var defaultPlantIdentifier = "plant-alpha";
        var plant = await context.Plants.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.Identifier == defaultPlantIdentifier);
        if (plant == null)
        {
            plant = Plant.Create("Planta Alfa", defaultPlantIdentifier);
            context.Plants.Add(plant);
            await context.SaveChangesAsync();
            Console.WriteLine($"Default Plant created: {plant.Name}");
        }

        // 3. Create or Update Master System Admin User (Global - No Plant)
        var systemAdminRole = await context.Roles.IgnoreQueryFilters().FirstAsync(r => r.Name == "SystemAdmin");
        var adminEmail = "admin@orion.com";
        if (!await context.Users.IgnoreQueryFilters().AnyAsync(u => u.Email == adminEmail))
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("password123");
            await context.Database.ExecuteSqlRawAsync(
                "INSERT INTO Users (Id, Email, PasswordHash, RoleId, PlantId, IsActive, CreatedAt) VALUES ({0}, {1}, {2}, {3}, NULL, 1, GETUTCDATE())",
                Guid.NewGuid(), adminEmail, passwordHash, systemAdminRole.Id
            );
            Console.WriteLine($"Master Admin created: {adminEmail}");
        }

        // 4. Create or Update Plant Admin User (Enforce Plant Association)
        var plantAdminRole = await context.Roles.IgnoreQueryFilters().FirstAsync(r => r.Name == "PlantAdmin");
        var plantAdminEmail = "plantadmin@orion.com";
        var plantAdmin = await context.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Email == plantAdminEmail);
        if (plantAdmin == null)
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("password123");
            await context.Database.ExecuteSqlRawAsync(
                "INSERT INTO Users (Id, Email, PasswordHash, RoleId, PlantId, IsActive, CreatedAt) VALUES ({0}, {1}, {2}, {3}, {4}, 1, GETUTCDATE())",
                Guid.NewGuid(), plantAdminEmail, passwordHash, plantAdminRole.Id, plant.Id
            );
            Console.WriteLine($"Plant Admin created: {plantAdminEmail}");
        }
        else if (plantAdmin.PlantId == null)
        {
            await context.Database.ExecuteSqlRawAsync("UPDATE Users SET PlantId = {0} WHERE Email = {1}", plant.Id, plantAdminEmail);
            Console.WriteLine($"Plant Admin updated with PlantId: {plantAdminEmail}");
        }

        // 5. Create or Update Operator User (Enforce Plant Association)
        var operatorRole = await context.Roles.IgnoreQueryFilters().FirstAsync(r => r.Name == "Operator");
        var operatorEmail = "operator@orion.com";
        var operatorUser = await context.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Email == operatorEmail);
        if (operatorUser == null)
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("password123");
            await context.Database.ExecuteSqlRawAsync(
                "INSERT INTO Users (Id, Email, PasswordHash, RoleId, PlantId, IsActive, CreatedAt) VALUES ({0}, {1}, {2}, {3}, {4}, 1, GETUTCDATE())",
                Guid.NewGuid(), operatorEmail, passwordHash, operatorRole.Id, plant.Id
            );
            Console.WriteLine($"Operator created: {operatorEmail}");
        }
        else if (operatorUser.PlantId == null)
        {
            await context.Database.ExecuteSqlRawAsync("UPDATE Users SET PlantId = {0} WHERE Email = {1}", plant.Id, operatorEmail);
            Console.WriteLine($"Operator updated with PlantId: {operatorEmail}");
        }

        // 6. Create or Update Viewer User (Enforce Plant Association)
        var viewerRole = await context.Roles.IgnoreQueryFilters().FirstAsync(r => r.Name == "Viewer");
        var viewerEmail = "viewer@orion.com";
        var viewerUser = await context.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Email == viewerEmail);
        if (viewerUser == null)
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("password123");
            await context.Database.ExecuteSqlRawAsync(
                "INSERT INTO Users (Id, Email, PasswordHash, RoleId, PlantId, IsActive, CreatedAt) VALUES ({0}, {1}, {2}, {3}, {4}, 1, GETUTCDATE())",
                Guid.NewGuid(), viewerEmail, passwordHash, viewerRole.Id, plant.Id
            );
            Console.WriteLine($"Viewer created: {viewerEmail}");
        }
        else if (viewerUser.PlantId == null)
        {
            await context.Database.ExecuteSqlRawAsync("UPDATE Users SET PlantId = {0} WHERE Email = {1}", plant.Id, viewerEmail);
            Console.WriteLine($"Viewer updated with PlantId: {viewerEmail}");
        }
    }
}
