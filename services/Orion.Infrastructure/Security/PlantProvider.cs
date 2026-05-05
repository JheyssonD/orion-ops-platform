using Microsoft.AspNetCore.Http;
using Orion.Domain.Abstractions;
using System;
using System.Security.Claims;

namespace Orion.Infrastructure.Security;

public class PlantProvider : IPlantProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public PlantProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid PlantId
    {
        get
        {
            // 1. Try to get from JWT claims (Primary source for security)
            var claims = _httpContextAccessor.HttpContext?.User?.Claims;
            var plantIdClaim = claims?.FirstOrDefault(c => c.Type == "plant_id" || c.Type == "tenant_id")?.Value;

            if (Guid.TryParse(plantIdClaim, out var plantId))
            {
                return plantId;
            }

            // 2. Fallback to X-Plant-Id header (Useful for SuperAdmin operations or bootstrapping)
            var plantIdHeader = _httpContextAccessor.HttpContext?.Request.Headers["X-Plant-Id"].ToString();
            if (Guid.TryParse(plantIdHeader, out var headerPlantId))
            {
                return headerPlantId;
            }

            return Guid.Empty;
        }
    }
}
