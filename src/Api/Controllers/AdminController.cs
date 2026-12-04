using Api.Dtos.Users;
using Application.Common.Interfaces.Queries.Users;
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

        return Ok(users.Select(UserDto.FromDomainModel).ToList());
    }
}