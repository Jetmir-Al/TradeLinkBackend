using Microsoft.AspNetCore.Mvc;
using TradeLinkBackend.Application.Organization.Interfaces;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Controllers.Organization;

[ApiController]
[Route("api/v1/role")]  
public class RoleEndpoints(IRoleService roleService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Role>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAvailableRoles(CancellationToken cancellationToken)
    {
        var roles = await roleService.GetAvailableRolesAsync(cancellationToken);
        return Ok(roles);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateCustomRole(CreateRoleRequestDto request, CancellationToken cancellationToken)
    {
        await roleService.CreateCustomRoleAsync(request, cancellationToken);
        return Ok();
    }

    [HttpDelete("{roleId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteCustomRole(Guid roleId, CancellationToken cancellationToken)
    {
        await roleService.DeleteCustomRoleAsync(roleId, cancellationToken);
        return Ok();
    }

    [HttpPut("{roleId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateCustomRole(Guid roleId, [FromBody] UpdateRoleRequestDto request, CancellationToken cancellationToken)
    {
        await roleService.UpdateRoleByIdAsync(roleId, request, cancellationToken);
        return Ok();
    }   
}
