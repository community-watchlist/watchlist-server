using Api.Dtos.Users;
using Api.Extensions;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries.Users;
using Application.Users.Commands;
using Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Authorize(Roles = "admin")]
[Route("admin")]
public class AdminUsersController(ISender sender, 
    IUserQueries userQueries) : ControllerBase
{
    [Tags("Admin Users")]
    [HttpGet("users")]
    public async Task<ActionResult<IReadOnlyList<AdminUserDto>>> GetUsers(
        CancellationToken cancellationToken)
    {
        var users = await userQueries.GetAllForAdmin(cancellationToken);

        return users.Select(AdminUserDto.FromDomainModel).ToList();
    }

    [Tags("Admin Users")]
    [HttpGet("users/{userId:guid}")]
    public async Task<ActionResult<AdminUserDto>> GetUserById(
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var user = await userQueries.GetByIdForAdmin(new UserId(userId), cancellationToken);

        return user.Match<ActionResult<AdminUserDto>>(
            u => AdminUserDto.FromDomainModel(u),
            () => NotFound());
    }

    [Tags("Admin Users")]
    [HttpGet("users/{username}")]
    public async Task<ActionResult<AdminUserDto>> GetUserByUsername(
        [FromRoute] string username,
        CancellationToken cancellationToken)
    {
        var user = await userQueries.GetByUsernameForAdmin(username, cancellationToken);

        return user.Match<ActionResult<AdminUserDto>>(
            u => AdminUserDto.FromDomainModel(u),
            () => NotFound());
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
    
    [Tags("Admin Users")]
    [HttpPatch("users/{userId:guid}/restore")]
    public async Task<ActionResult<AdminUserDto>> RestoreUser(
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var input = new RestoreUserCommand
        {
            UserId = userId
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<AdminUserDto>>(
            u => AdminUserDto.FromDomainModel(u),
            error => error.ToObjectResult());
    }
}