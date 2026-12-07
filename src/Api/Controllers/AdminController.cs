using Api.Dtos.Episodes;
using Api.Dtos.Genres;
using Api.Dtos.Titles;
using Api.Dtos.Users;
using Api.Extensions;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries.Users;
using Application.Episodes.Commands;
using Application.Genres.Commands;
using Application.Titles.Commands;
using Application.Titles.Commands.TitlePosters;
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

    [Tags("Admin Titles")]
    [HttpPost("titles")]
    public async Task<ActionResult<TitleDto>> CreateTitle(
        [FromBody] CreateTitleDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateTitleCommand
        {
            TitleType = request.TitleType,
            Provider = request.Provider,
            ExternalId = request.ExternalId,
            OriginalTitle = request.Title,
            Overview = request.Overview,
            TitleReleaseStatus = request.ReleaseStatus,
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<TitleDto>>(
            t => TitleDto.FromDomainModel(t),
            e => e.ToObjectResult());
    }
    
    [Tags("Admin Titles")]
    [HttpPut("titles/{titleId:guid}")]
    public async Task<ActionResult<TitleDetailsDto>> UpdateTitle(
        [FromRoute] Guid titleId,
        [FromBody] UpdateTitleDto request,
        CancellationToken cancellationToken)
    {
        var attributes = request.Attributes != null 
            ? UpdateTitleAttributesDto.ToDomainModel(request.Attributes)
            : null;
        var input = new UpdateTitleCommand
        {
            TitleId = titleId,
            TitleType = request.TitleType,
            Provider = request.Provider,
            ExternalId = request.ExternalId,
            OriginalTitle = request.Title,
            Overview = request.Overview,
            TitleReleaseStatus = request.ReleaseStatus,
            Attributes = attributes,
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<TitleDetailsDto>>(
            t => TitleDetailsDto.FromDomainModel(t),
            e => e.ToObjectResult());
    }
    
    [Tags("Admin Titles")]
    [HttpDelete("titles/{titleId:guid}")]
    public async Task<ActionResult<TitleDto>> DeleteTitle(
        [FromRoute] Guid titleId,
        CancellationToken cancellationToken)
    {
        var input = new DeleteTitleCommand
        {
            TitleId = titleId,
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<TitleDto>>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }
    
    [Tags("Admin Titles")]
    [HttpPost("titles/{titleId:guid}/refresh")]
    public async Task<ActionResult<TitleDetailsDto>> RefreshTitle(
        [FromRoute] Guid titleId,
        CancellationToken cancellationToken)
    {
        var input = new RefreshTitleCommand
        {
            TitleId = titleId,
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<TitleDetailsDto>>(
            t => TitleDetailsDto.FromDomainModel(t),
            e => e.ToObjectResult());
    }
    
    [Tags("Admin Titles")]
    [HttpPost("titles/{titleId:guid}/poster")]
    public async Task<ActionResult<TitlePosterDto>> CreateTitlePoster(
        [FromRoute] Guid titleId,
        [FromForm] IFormFile imageFile,
        CancellationToken cancellationToken)
    {
        var input = new CreateTitlePosterCommand()
        {
            TitleId = titleId,
            FileName = imageFile.FileName,
            FileStream = imageFile.OpenReadStream(),
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<TitlePosterDto>>(
            tp => TitlePosterDto.FromDomainModel(tp),
            e => e.ToObjectResult());
    }
    
    [Tags("Admin Titles")]
    [HttpPut("titles/{titleId:guid}/poster")]
    public async Task<ActionResult<TitlePosterDto>> UpdateTitlePoster(
        [FromRoute] Guid titleId,
        [FromForm] IFormFile imageFile,
        CancellationToken cancellationToken)
    {
        var input = new UpdateTitlePosterCommand()
        {
            TitleId = titleId,
            FileName = imageFile.FileName,
            FileStream = imageFile.OpenReadStream(),
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<TitlePosterDto>>(
            tp => TitlePosterDto.FromDomainModel(tp),
            e => e.ToObjectResult());
    }
    
    [Tags("Admin Titles")]
    [HttpDelete("titles/{titleId:guid}/poster")]
    public async Task<ActionResult<TitlePosterDto>> DeleteTitlePoster(
        [FromRoute] Guid titleId,
        CancellationToken cancellationToken)
    {
        var input = new DeleteTitlePosterCommand()
        {
            TitleId = titleId,
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<TitlePosterDto>>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }
    
    [Tags("Admin Episodes")]
    [HttpPost("episodes")]
    public async Task<ActionResult<EpisodeDto>> CreateEpisode(
        [FromBody] CreateEpisodeDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateEpisodeCommand
        {
            TitleId = request.TitleId,
            Provider = request.Provider,
            ExternalId = request.ExternalId,
            OriginalTitle = request.Title,
            Overview = request.Overview,
            Position = request.Position,
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<EpisodeDto>>(
            ep => EpisodeDto.FromDomainModel(ep),
            e => e.ToObjectResult());
    }
    
    [Tags("Admin Episodes")]
    [HttpPut("episodes/{episodeId:guid}")]
    public async Task<ActionResult<EpisodeDto>> UpdateEpisode(
        [FromRoute] Guid episodeId,
        [FromBody] UpdateEpisodeDto request,
        CancellationToken cancellationToken)
    {
        var attributes = request.Attributes != null
            ? UpdateEpisodeAttributesDto.ToDomainModel(request.Attributes)
            : null;
        
        var input = new UpdateEpisodeCommand
        {
            EpisodeId = episodeId,
            Provider = request.Provider,
            ExternalId = request.ExternalId,
            OriginalTitle = request.Title,
            Overview = request.Overview,
            Position = request.Position,
            Attributes = attributes,
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<EpisodeDto>>(
            ep => EpisodeDto.FromDomainModel(ep),
            e => e.ToObjectResult());
    }
    
    [Tags("Admin Episodes")]
    [HttpDelete("episodes/{episodeId:guid}")]
    public async Task<ActionResult<EpisodeDto>> DeleteEpisode(
        [FromRoute] Guid episodeId,
        CancellationToken cancellationToken)
    {
        var input = new DeleteEpisodeCommand
        {
            EpisodeId = episodeId,
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<EpisodeDto>>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }
    
    [Tags("Admin Episodes")]
    [HttpPost("episodes/{episodeId:guid}/refresh")]
    public async Task<ActionResult<EpisodeDto>> RefreshEpisode(
        [FromRoute] Guid episodeId,
        CancellationToken cancellationToken)
    {
        var input = new RefreshEpisodeCommand
        {
            EpisodeId = episodeId,
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<EpisodeDto>>(
            ep => EpisodeDto.FromDomainModel(ep),
            e => e.ToObjectResult());
    }
    
    [Tags("Admin Episodes")]
    [HttpPost("episodes")]
    public async Task<ActionResult<EpisodeDto>> CreateEpisode(
        [FromBody] CreateEpisodeDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateEpisodeCommand
        {
            TitleId = request.TitleId,
            Provider = request.Provider,
            ExternalId = request.ExternalId,
            OriginalTitle = request.Title,
            Overview = request.Overview,
            Position = request.Position,
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<EpisodeDto>>(
            ep => EpisodeDto.FromDomainModel(ep),
            e => e.ToObjectResult());
    }
    
    [Tags("Admin Episodes")]
    [HttpPut("episodes/{episodeId:guid}")]
    public async Task<ActionResult<EpisodeDto>> UpdateEpisode(
        [FromRoute] Guid episodeId,
        [FromBody] UpdateEpisodeDto request,
        CancellationToken cancellationToken)
    {
        var attributes = request.Attributes != null
            ? UpdateEpisodeAttributesDto.ToDomainModel(request.Attributes)
            : null;
        
        var input = new UpdateEpisodeCommand
        {
            EpisodeId = episodeId,
            Provider = request.Provider,
            ExternalId = request.ExternalId,
            OriginalTitle = request.Title,
            Overview = request.Overview,
            Position = request.Position,
            Attributes = attributes,
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<EpisodeDto>>(
            ep => EpisodeDto.FromDomainModel(ep),
            e => e.ToObjectResult());
    }
    
    [Tags("Admin Episodes")]
    [HttpDelete("episodes/{episodeId:guid}")]
    public async Task<ActionResult<EpisodeDto>> DeleteEpisode(
        [FromRoute] Guid episodeId,
        CancellationToken cancellationToken)
    {
        var input = new DeleteEpisodeCommand
        {
            EpisodeId = episodeId,
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<EpisodeDto>>(
            ep => EpisodeDto.FromDomainModel(ep),
            e => e.ToObjectResult());
    }
    
    [Tags("Admin Episodes")]
    [HttpPost("episodes/{episodeId:guid}/refresh")]
    public async Task<ActionResult<EpisodeDto>> RefreshEpisode(
        [FromRoute] Guid episodeId,
        CancellationToken cancellationToken)
    {
        var input = new RefreshEpisodeCommand
        {
            EpisodeId = episodeId,
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<EpisodeDto>>(
            ep => EpisodeDto.FromDomainModel(ep),
            e => e.ToObjectResult());
    }
    
    [Tags("Admin Genres")]
    [HttpPost("genres")]
    public async Task<ActionResult<GenreDto>> CreateGenre(
        [FromBody] CreateGenreDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateGenreCommand
        {
            Name = request.Name,
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<GenreDto>>(
            ep => GenreDto.FromDomainModel(ep),
            e => e.ToObjectResult());
    }
    
    [Tags("Admin Genres")]
    [HttpPut("genres/{genreId:guid}")]
    public async Task<ActionResult<GenreDto>> UpdateGenre(
        [FromRoute] Guid genreId,
        [FromBody] UpdateGenreDto request,
        CancellationToken cancellationToken)
    {
        var input = new UpdateGenreCommand
        {
            GenreId = genreId,
            Name = request.Name,
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<GenreDto>>(
            ep => GenreDto.FromDomainModel(ep),
            e => e.ToObjectResult());
    }
    
    [Tags("Admin Genres")]
    [HttpDelete("genres/{genreId:guid}")]
    public async Task<ActionResult<GenreDto>> UpdateGenre(
        [FromRoute] Guid genreId,
        CancellationToken cancellationToken)
    {
        var input = new DeleteGenreCommand
        {
            GenreId = genreId,
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<GenreDto>>(
            ep => GenreDto.FromDomainModel(ep),
            e => e.ToObjectResult());
    }
}