using Orion.Domain.Common;
using System;
using System.Collections.Generic;

namespace Orion.Domain.Aggregates.Users;

public class User : AggregateRoot
{
    private User(Guid id, string email, string passwordHash, Guid tenantId, Guid roleId) 
        : base(id)
    {
        Email = email;
        PasswordHash = passwordHash;
        TenantId = tenantId;
        RoleId = roleId;
    }

    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid RoleId { get; private set; }
    
    // Navigation property (optional for Domain, but useful for EF)
    public Role Role { get; private set; } = null!;

    public static User Create(string email, string passwordHash, Guid tenantId, Guid roleId)
    {
        return new User(Guid.NewGuid(), email, passwordHash, tenantId, roleId);
    }
}

public class Role : Entity
{
    private readonly List<Permission> _permissions = new();

    private Role(Guid id, string name) : base(id)
    {
        Name = name;
    }

    public string Name { get; private set; }
    public IReadOnlyCollection<Permission> Permissions => _permissions.AsReadOnly();

    public static Role Create(string name)
    {
        return new Role(Guid.NewGuid(), name);
    }

    public void AddPermission(Permission permission)
    {
        if (!_permissions.Contains(permission))
        {
            _permissions.Add(permission);
        }
    }
}

public class Permission : Entity
{
    private Permission(Guid id, string name) : base(id)
    {
        Name = name;
    }

    public string Name { get; private set; }

    public static Permission Create(string name)
    {
        return new Permission(Guid.NewGuid(), name);
    }
}
