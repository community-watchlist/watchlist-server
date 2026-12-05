using Api.Dtos.Users;
using Api.Extensions;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries.Users;
using Application.Users.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Authorize(Roles = "admin")]
[Route("admin")]
public class AdminUsersController(ISender sender, IUserQueries userQueries) : ControllerBase
{
    [Tags("Admin Users")]
    [HttpGet("users")]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> GetUsers(
        CancellationToken cancellationToken)
    {
        var users = await userQueries.GetAll(cancellationToken);

        return users.Select(UserDto.FromDomainModel).ToList();
    }

    [Tags("Admin Users")]
    [HttpPatch("users/{userId:guid}/role")]
    public async Task<ActionResult<UserDto>> UpdateUserRole(
        [FromRoute] Guid userId,
        [FromBody] UpdateUserRoleDto request,
        CancellationToken cancellationToken)
    {
        var currentUserId = HttpContext.GetUserId();

        var input = new UpdateUserRoleCommand
        {
            CurrentUserId = currentUserId.Value,
            UserId = userId,
            Role = request.Role
        };
        
        var result = await sender.Send(input, cancellationToken);
        
        return result.Match<ActionResult<UserDto>>(
            u => UserDto.FromDomainModel(u),
            e => e.ToObjectResult());
    }
}