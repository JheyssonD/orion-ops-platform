using Orion.Domain.Common;
using Orion.Domain.Aggregates.Plants;
using System;
using System.Collections.Generic;

namespace Orion.Domain.Aggregates.Users;

public class User : AggregateRoot
{
    private User(Guid id, string email, string passwordHash, Guid? plantId, Guid roleId) 
        : base(id, plantId ?? Guid.Empty) // BaseEntity still uses Guid.Empty for global
    {
        Email = email;
        PasswordHash = passwordHash;
        PlantId = plantId;
        RoleId = roleId;
    }

    private User() { } // EF Core

    public string Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public Guid RoleId { get; private set; }
    public Guid? PlantId { get; private set; }
    
    public Role Role { get; private set; } = null!;
    public Plant? Plant { get; private set; }

    public static User Create(string email, string passwordHash, Guid? plantId, Guid roleId)
    {
        return new User(Guid.NewGuid(), email, passwordHash, plantId, roleId);
    }

    public void UpdateRole(Guid roleId)
    {
        RoleId = roleId;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}

// Keeping Role and Permission simple for now as they are shared/tenant-specific?
// Actually, usually Roles/Permissions are either global or per tenant.
// For Phase 1, let's make them Tenant-specific too.

public class Role : BaseEntity
{
    private readonly List<Permission> _permissions = new();

    private Role(Guid id, Guid plantId, string name) : base(id, plantId)
    {
        Name = name;
    }

    private Role() { }

    public string Name { get; private set; } = null!;
    public IReadOnlyCollection<Permission> Permissions => _permissions.AsReadOnly();

    public static Role Create(Guid plantId, string name)
    {
        return new Role(Guid.NewGuid(), plantId, name);
    }

    public void AddPermission(Permission permission)
    {
        if (!_permissions.Contains(permission))
        {
            _permissions.Add(permission);
        }
    }
}

public class Permission : BaseEntity
{
    private Permission(Guid id, Guid plantId, string name) : base(id, plantId)
    {
        Name = name;
    }

    private Permission() { }

    public string Name { get; private set; } = null!;

    public static Permission Create(Guid plantId, string name)
    {
        return new Permission(Guid.NewGuid(), plantId, name);
    }
}
