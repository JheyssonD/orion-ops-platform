using Microsoft.AspNetCore.Http;
using Orion.Domain.Abstractions;
using System;
using System.Security.Claims;

namespace Orion.Infrastructure.Security;

public class TenantProvider : ITenantProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid TenantId
    {
        get
        {
            var tenantIdClaim = _httpContextAccessor.HttpContext?.User?.Claims
                .FirstOrDefault(c => c.Type == "tenant_id")?.Value;

            if (Guid.TryParse(tenantIdClaim, out var tenantId))
            {
                return tenantId;
            }

            // In a real industrial app, we might throw or return a safe default if authorized.
            // For bootstrap, we'll return Empty if not found (e.g. during register/login).
            return Guid.Empty;
        }
    }
}
