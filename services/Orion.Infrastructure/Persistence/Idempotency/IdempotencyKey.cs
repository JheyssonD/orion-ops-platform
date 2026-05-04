using System;

namespace Orion.Infrastructure.Persistence.Idempotency;

public class IdempotencyKey
{
    public string Key { get; set; } = null!;
    public Guid TenantId { get; set; }
    public string CommandName { get; set; } = null!;
    public string? ResponseContent { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
