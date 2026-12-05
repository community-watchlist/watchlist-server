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
    public async Task<ActionResult<IReadOnlyList<AdminUserDto>>> GetUsers(
        CancellationToken cancellationToken)
    {
        var users = await userQueries.GetAll(cancellationToken);

        return users.Select(AdminUserDto.FromDomainModel).ToList();
    }

    [Tags("Admin Users")]
    [HttpPatch("users/{userId:guid}/role")]
    public async Task<ActionResult<AdminUserDto>> UpdateUserRole(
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
        
        return result.Match<ActionResult<AdminUserDto>>(
            u => AdminUserDto.FromDomainModel(u),
            e => e.ToObjectResult());
    }
    
    [Tags("Admin Users")]
    [HttpDelete("users/{userId:guid}")]
    public async Task<ActionResult<AdminUserDto>> DeleteUser(
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var currentUserId = HttpContext.GetUserId();

        var input = new DeleteUserByAdminCommand
        {
            CurrentUserId = currentUserId.Value,
            UserId = userId
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<AdminUserDto>>(
            u => AdminUserDto.FromDomainModel(u),
            e => e.ToObjectResult());
    }
}