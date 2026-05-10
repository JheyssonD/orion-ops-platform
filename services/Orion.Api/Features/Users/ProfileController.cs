using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Users;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Orion.Api.Features.Users;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IPlantProvider _plantProvider;

    public ProfileController(IUserRepository userRepository, IPlantProvider plantProvider)
    {
        _userRepository = userRepository;
        _plantProvider = plantProvider;
    }

    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        // Use the token email claim to find the user
        var email = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Email)?.Value 
                    ?? User.Claims.FirstOrDefault(c => c.Type == "email")?.Value;
        if (string.IsNullOrEmpty(email)) return Unauthorized();

        var user = await _userRepository.GetByEmailCrossTenantAsync(email);
        if (user is null) return NotFound();

        // SystemAdmin has null PlantId in DB, but Guid.Empty in context logic
        return Ok(new
        {
            Id = user.Id.ToString(),
            Name = user.Email.Split('@')[0],
            Role = user.Role.Name,
            PlantId = user.PlantId?.ToString(),
            EnabledFeatures = new[] { "oee-dashboard", "orders", "orders-dashboard", "hourly-production", "gap-dashboard" } // Hardcoded for now
        });
    }
}
