using Microsoft.AspNetCore.Mvc;
using TradeLinkBackend.Application.Organization.Interfaces;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Controllers.Organization;

[ApiController]
[Route("api/v1/tenant")]
public class TenantEndpoints(ITenantService tenantService) : ControllerBase
{
    [HttpGet("profile")]
    [ProducesResponseType(typeof(Tenant), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCurrentTenant(CancellationToken cancellationToken)
    {
        var tenant = await tenantService.GetCurrentTenantAsync(cancellationToken);
        return Ok(tenant);
    }

    [HttpPut("profile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateCurrentTenant([FromBody] UpdateTenantProfileRequestDto requestDto, CancellationToken cancellationToken)
    {
        await tenantService.UpdateProfileAsync(requestDto, cancellationToken);
        return Ok();
    }

    [HttpGet("verified-suppliers")]
    [ProducesResponseType(typeof(IReadOnlyList<Tenant>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetVerifiedSuppliers([FromQuery] string? searchTerm, CancellationToken cancellationToken)
    {
        var suppliers = await tenantService.SearchVerifiedSuppliersAsync(searchTerm, cancellationToken);
        return Ok(suppliers);
    }
}
