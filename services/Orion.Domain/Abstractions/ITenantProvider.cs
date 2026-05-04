using System;

namespace Orion.Domain.Abstractions;

public interface ITenantProvider
{
    Guid TenantId { get; }
}
