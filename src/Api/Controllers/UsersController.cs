using Api.Dtos.Users;
using Api.Dtos.Watchlists;
using Api.Extensions;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries.Users;
using Application.Common.Interfaces.Queries.Watchlists;
using Application.Users.Commands;
using Application.Users.Commands.Banner;
using Application.Users.Commands.Picture;
using Application.Users.Commands.UserScores.UserScoreEpisodes;
using Application.Users.Commands.UserScores.UserScoreTitles;
using Application.Watchlists.Commands;
using Application.Watchlists.Commands.Banner;
using Application.Watchlists.Commands.Items;
using Domain.Watchlists.Items;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Authorize]
[Route("users")]
[ApiController]
public class UsersController(
    ISender sender,
    IUserQueries userQueries,
    IWatchlistQueries watchlistQueries,
    IWatchlistItemQueries watchlistItemQueries) : ControllerBase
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
        [FromBody] UpdateUserPictureDto request,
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
        [FromBody] UpdateUserBannerDto request,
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

    [Tags("Search")]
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
    
    [Tags("Search")]
    [AllowAnonymous]
    [HttpGet("{username}/watchlist")]
    public async Task<ActionResult<WatchlistDto>> GetUserWatchlist(
        [FromRoute] string username,
        CancellationToken cancellationToken)
    {
        var watchlist = await watchlistQueries.GetByUsername(username, cancellationToken);

        return watchlist.Match<ActionResult<WatchlistDto>>(
            w => WatchlistDto.FromDomainModel(w),
            () => NotFound());
    }
    
    [Tags("Search")]
    [AllowAnonymous]
    [HttpGet("{username}/watchlist/items")]
    public async Task<ActionResult<IReadOnlyList<WatchlistItemDto>>> GetUserWatchlistItems(
        [FromRoute] string username,
        CancellationToken cancellationToken)
    {
        var items = await watchlistItemQueries.GetPublicByUsername(username, cancellationToken);

        return items.Match<ActionResult<IReadOnlyList<WatchlistItemDto>>>(
            list => Ok(list.Select(WatchlistItemDto.FromDomainModel).ToList()),
            () => NotFound());
    }
    
    [Tags("UserTitleScores")]
    [HttpPut("me/scores/title/{id:guid}")]
    public async Task<ActionResult<UserScoreTitleDto>> UpdateTitleScore(
        [FromRoute] Guid id,
        [FromBody] UpdateUserScoreTitleDto request,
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
        [FromBody] UpdateUserScoreEpisodeDto request,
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
    
    [Tags("Watchlists")]
    [HttpGet("me/watchlist")]
    public async Task<ActionResult<WatchlistDto>> GetWatchlist(CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();
        var watchlist = await watchlistQueries.GetByUserId(userId, cancellationToken);

        return watchlist.Match<ActionResult<WatchlistDto>>(
            w => WatchlistDto.FromDomainModel(w),
            () => NotFound());
    }

    [Tags("Watchlists")]
    [HttpPut("me/watchlist")]
    public async Task<ActionResult<WatchlistDto>> UpdateMyWatchlist(
        [FromBody] UpdateWatchlistDto request,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();

        var input = new UpdateWatchlistCommand
        {
            UserId = userId.Value,
            IsPublic = request.IsPublic
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<WatchlistDto>>(
            w => WatchlistDto.FromDomainModel(w),
            e => e.ToObjectResult());
    }
    
    [Tags("Watchlist Banners")]
    [HttpPut("me/watchlist/banner")]
    public async Task<ActionResult<WatchlistBannerDto>> UpdateWatchlistBanner(
        [FromBody] UpdateWatchlistBannerDto request,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();

        var input = new UpdateWatchlistBannerCommand
        {
            UserId = userId.Value,
            OriginalFileName = request.OriginalFileName,
            FileUrl = request.FileUrl
        };
        
        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<WatchlistBannerDto>>(
            w => WatchlistBannerDto.FromDomainModel(w),
            e => e.ToObjectResult());
    }
    
    [Tags("Watchlist Banners")]
    [HttpDelete("me/watchlist/banner")]
    public async Task<ActionResult> DeleteWatchlistBanner(CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();
        var input = new DeleteWatchlistBannerCommand { UserId = userId.Value };
        
        var result = await sender.Send(input, cancellationToken);
        
        return result.Match<ActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }
    
    [Tags("Watchlist Item")]
    [HttpGet("me/watchlist/items")]
    public async Task<ActionResult<IReadOnlyList<WatchlistItemDto>>> GetMyWatchlistItems(
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();
        var items = await watchlistItemQueries.GetAllByUserId(userId, cancellationToken);
    
        return items.Select(WatchlistItemDto.FromDomainModel).ToList();
    }

    [Tags("Watchlist Item")]
    [HttpGet("me/watchlist/items/{id:guid}")]
    public async Task<ActionResult<WatchlistItemDto>> GetMyWatchlistItemById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();
        var item = await watchlistItemQueries.GetByIdAndUserId(new WatchlistItemId(id), userId, cancellationToken);
    
        return item.Match<ActionResult<WatchlistItemDto>>(
            i => WatchlistItemDto.FromDomainModel(i),
            () => NotFound());
    }

    [Tags("Watchlist Item")]
    [HttpPost("me/watchlist/items")]
    public async Task<ActionResult<WatchlistItemDto>> CreateMyWatchlistItem(
        [FromBody] CreateWatchlistItemDto request,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();

        var input = new CreateWatchlistItemCommand
        {
            UserId = userId.Value,
            TitleId = request.TitleId,
            Status = request.Status,
            Progress = request.Progress,
            Tags = request.Tags,
            Notes = request.Notes,
            StartedAt = request.StartedAt,
            FinishedAt = request.FinishedAt
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<WatchlistItemDto>>(
            item => WatchlistItemDto.FromDomainModel(item),
            e => e.ToObjectResult());
    }
    
    [Tags("Watchlist Item")]
    [HttpPut("me/watchlist/items/{id:guid}")]
    public async Task<ActionResult<WatchlistItemDto>> UpdateMyWatchlistItem(
        [FromRoute] Guid id,
        [FromBody] UpdateWatchlistItemDto request,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();

        var input = new UpdateWatchlistItemCommand
        {
            UserId = userId.Value,
            WatchlistItemId = id,
            Status = request.Status,
            Progress = request.Progress,
            Tags = request.Tags,
            Notes = request.Notes,
            StartedAt = request.StartedAt,
            FinishedAt = request.FinishedAt
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<WatchlistItemDto>>(
            item => WatchlistItemDto.FromDomainModel(item),
            e => e.ToObjectResult());
    }

    [Tags("Watchlist Item")]
    [HttpDelete("me/watchlist/items/{id:guid}")]
    public async Task<IActionResult> DeleteMyWatchlistItem(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.GetUserId();

        var input = new DeleteWatchlistItemCommand
        {
            UserId = userId.Value,
            WatchlistItemId = id
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }
}