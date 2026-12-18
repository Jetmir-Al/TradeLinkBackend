using Microsoft.AspNetCore.Mvc;
using TradeLinkBackend.Application.Organization.Interfaces;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Controllers.Organization;

[ApiController]
[Route("api/v1/user")]
public class UserEndpoints(IUserService userService) : ControllerBase
{

    [HttpGet("current")]
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCurrentUserInfoAsync(CancellationToken cancellationToken)
    {
        var userInfo = await userService.GetCurrentUserAsync(cancellationToken);
        return Ok(userInfo);
    }

    
    [HttpGet("team")]
    [ProducesResponseType(typeof(IReadOnlyList<User>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTeamMembersAsync(CancellationToken cancellationToken)
    {
        var teamMembers = await userService.GetTeamMembersAsync(cancellationToken);
        return Ok(teamMembers);
    }

    [HttpPost("team/invite")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> InviteMemberAsync([FromBody] InviteTeamMemberRequestDto request, CancellationToken cancellationToken)
    {
        await userService.InviteMemberAsync(request, cancellationToken);
        return Ok();
    }

    [HttpPut("team/{userId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateTeamMemberAsync([FromRoute] Guid userId, [FromBody] UpdateTeamMemberRequestDto request, CancellationToken cancellationToken)
    {
        await userService.UpdateMemberAsync(userId, request, cancellationToken);
        return Ok();
    }

    [HttpDelete("team/{userId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteTeamMemberAsync([FromRoute] Guid userId, CancellationToken cancellationToken)
    {
        await userService.RemoveMemberAsync(userId, cancellationToken);
        return Ok();
    }

}
