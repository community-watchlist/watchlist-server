using Api.Dtos.Users;
using Api.Extensions;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries.Users;
using Application.Users.Commands;
using Application.Users.Commands.Banner;
using Application.Users.Commands.Picture;
using Application.Users.Commands.UserScores.UserScoreEpisodes;
using Application.Users.Commands.UserScores.UserScoreTitles;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Authorize]
[Route("users")]
[ApiController]
public class UsersController(
    ISender sender,
    IUserQueries userQueries) : ControllerBase
{
    [Tags("Users")]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetMe(CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();
        var user = await userQueries.GetById(userId, cancellationToken);

        return user.Match<ActionResult<UserDto>>(
            u => UserDto.FromDomainModel(u),
            () => NotFound());
    }

    [Tags("Users")]
    [HttpPut("me")]
    public async Task<ActionResult<UserDto>> UpdateMe(
        [FromBody] UpdateUserDto request,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();

        var input = new UpdateUserCommand
        {
            UserId = userId.Value,
            Username = request.Username,
            DisplayName = request.DisplayName,
            Email = request.Email,
            Bio = request.Bio,
            LanguageCode = request.LanguageCode,
            BirthDate = request.Attributes?.BirthDate,
            Website = request.Attributes?.Website,
            Location = request.Attributes?.Location
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<UserDto>>(
            u => UserDto.FromDomainModel(u),
            e => e.ToObjectResult());
    }
    
    [Tags("Users")]
    [HttpDelete("me")]
    public async Task<IActionResult> DeleteMe(CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();
        var input = new DeleteUserCommand { UserId = userId.Value };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }

    [Tags("User Pictures")]
    [HttpPut("me/picture")]
    public async Task<ActionResult<UserPictureDto>> UpdatePicture(
        [FromBody] UserPictureDto.UpdateUserPictureDto request,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();

        var input = new UpdateUserPictureCommand
        {
            UserId = userId.Value,
            OriginalFileName = request.OriginalFileName,
            FileUrl = request.FileUrl
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<UserPictureDto>>(
            p => UserPictureDto.FromDomainModel(p),
            e => e.ToObjectResult());
    }
    
    [Tags("User Pictures")]
    [HttpDelete("me/picture")]
    public async Task<IActionResult> DeletePicture(CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();
        var input = new DeleteUserPictureCommand { UserId = userId.Value };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }

    [Tags("User Banners")]
    [HttpPut("me/banner")]
    public async Task<ActionResult<UserBannerDto>> UpdateBanner(
        [FromBody] UserBannerDto.UpdateUserBannerDto request,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();

        var input = new UpdateUserBannerCommand
        {
            UserId = userId.Value,
            OriginalFileName = request.OriginalFileName,
            FileUrl = request.FileUrl
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<UserBannerDto>>(
            b => UserBannerDto.FromDomainModel(b),
            e => e.ToObjectResult());
    }

    [Tags("User Banners")]
    [HttpDelete("me/banner")]
    public async Task<IActionResult> DeleteBanner(CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();
        var input = new DeleteUserBannerCommand { UserId = userId.Value };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }

    [Tags("Users")]
    [AllowAnonymous]
    [HttpGet("{username}")]
    public async Task<ActionResult<UserDto>> GetByUsername(
        [FromRoute] string username,
        CancellationToken cancellationToken)
    {
        var user = await userQueries.GetByUsername(username, cancellationToken);

        return user.Match<ActionResult<UserDto>>(
            u => UserDto.FromDomainModel(u),
            () => NotFound());
    }
    
    [Tags("UserTitleScores")]
    [HttpPut("me/scores/title/{id:guid}")]
    public async Task<ActionResult<UserScoreTitleDto>> UpdateTitleScore(
        [FromRoute] Guid id,
        [FromBody] UserScoreTitleDto.UpdateUserScoreTitleDto request,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();

        var input = new UpdateUserScoreTitleCommand
        {
            UserId = userId.Value,
            TitleId = id,
            Score = request.Score
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<UserScoreTitleDto>>(
            score => UserScoreTitleDto.FromDomainModel(score),
            e => e.ToObjectResult());
    }

    [Tags("UserTitleScores")]
    [HttpDelete("me/scores/title/{id:guid}")]
    public async Task<IActionResult> DeleteTitleScore(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();
        var input = new DeleteUserScoreTitleCommand
        {
            UserId = userId.Value,
            TitleId = id
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }

    [Tags("UserEpisodeScores")]
    [HttpPut("me/scores/episode/{id:guid}")]
    public async Task<ActionResult<UserScoreEpisodeDto>> UpdateEpisodeScore(
        [FromRoute] Guid id,
        [FromBody] UserScoreEpisodeDto.UpdateUserScoreEpisodeDto request,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();

        var input = new UpdateUserScoreEpisodeCommand
        {
            UserId = userId.Value,
            EpisodeId = id,
            Score = request.Score
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<UserScoreEpisodeDto>>(
            score => UserScoreEpisodeDto.FromDomainModel(score),
            e => e.ToObjectResult());
    }

    [Tags("UserEpisodeScores")]
    [HttpDelete("me/scores/episode/{id:guid}")]
    public async Task<IActionResult> DeleteEpisodeScore(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();
        var input = new DeleteUserScoreEpisodeCommand
        {
            UserId = userId.Value,
            EpisodeId = id
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }
}