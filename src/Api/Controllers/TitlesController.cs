using Api.Dtos.Episodes;
using Api.Dtos.Titles;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries.Titles;
using Application.Episodes.Commands;
using Application.Titles.Commands;
using Domain.Titles;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("titles")]
[ApiController]
public class TitlesController(ISender sender, ITitleQueries titleQueries) : ControllerBase
{
    [Tags("Titles")]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TitleShortDto>>> GetAll(CancellationToken cancellationToken)
    {
        var titles = await titleQueries.GetAll(null, cancellationToken);
        return titles.Select(TitleShortDto.FromDomainModel).ToList();
    }
    
    [Tags("Titles")]
    [HttpGet("{titleId:guid}")]
    public async Task<ActionResult<TitleDto>> GetById(
        [FromRoute] Guid titleId,
        CancellationToken cancellationToken)
    {
        var title = await titleQueries.GetById(new TitleId(titleId), null, cancellationToken);
        return title.Match<ActionResult<TitleDto>>(
            t => TitleDto.FromDomainModel(t),
            () => NotFound());
    }
    
    [Tags("Titles")]
    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<TitleShortDto>>> Search(
        [FromQuery] string query,
        CancellationToken cancellationToken)
    {
        var titles = await titleQueries.GetAllBySearch(query, null, cancellationToken);
        return titles.Select(TitleShortDto.FromDomainModel).ToList();
    }

    [Tags("Titles")]
    [HttpGet("{type}")]
    public async Task<ActionResult<IReadOnlyList<TitleShortDto>>> GetAllTyped(
        [FromRoute] string type,
        CancellationToken cancellationToken)
    {
        if (!IsValid(type)) return NotFound();
        var parsedType = TitleType.From(type);
        
        var titles = await titleQueries.GetAll(parsedType, cancellationToken);
        return titles.Select(TitleShortDto.FromDomainModel).ToList();
    }
    
    [Tags("Titles")]
    [HttpGet("{type}/{titleId:guid}")]
    public async Task<ActionResult<TitleDto>> GetByIdTyped(
        [FromRoute] string type,
        [FromRoute] Guid titleId,
        CancellationToken cancellationToken)
    {
        if (!IsValid(type)) return NotFound();
        var parsedType = TitleType.From(type);
        
        var input = new GetTitleWithProviderCommand
        {
            TitleId = titleId,
            TitleType = type
        };
        var result = await sender.Send(input, cancellationToken);
        
        return result.Match<ActionResult<TitleDto>>(
            t => TitleDto.FromDomainModel(t),
            e => e.ToObjectResult());
    }
    
    [Tags("Titles")]
    [HttpGet("{type}/{titleId:guid}/details")]
    public async Task<ActionResult<TitleDetailsDto>> GetByIdWithDetailsTyped(
        [FromRoute] string type,
        [FromRoute] Guid titleId,
        CancellationToken cancellationToken)
    {
        if (!IsValid(type)) return NotFound();
        
        var input = new GetTitleWithProviderCommand
        {
            TitleId = titleId,
            TitleType = type
        };
        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<TitleDetailsDto>>(
            t => TitleDetailsDto.FromDomainModel(t),
            e => e.ToObjectResult());
    }
    
    [Tags("Titles")]
    [HttpGet("{type}/{titleId:guid}/links")]
    public async Task<ActionResult<TitleLinksDto>> GetByIdWithLinksTyped(
        [FromRoute] string type,
        [FromRoute] Guid titleId,
        CancellationToken cancellationToken)
    {
        if (!IsValid(type)) return NotFound();
        
        var input = new GetTitleWithProviderCommand
        {
            TitleId = titleId,
            TitleType = type
        };
        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<TitleLinksDto>>(
            t => TitleLinksDto.FromDomainModel(t),
            e => e.ToObjectResult());
    }
    
    [Tags("Titles")]
    [HttpGet("{type}/{titleId:guid}/relations")]
    public async Task<ActionResult<TitleRelationsDto>> GetByIdWithRelationsTyped(
        [FromRoute] string type,
        [FromRoute] Guid titleId,
        CancellationToken cancellationToken)
    {
        if (!IsValid(type)) return NotFound();
        
        var input = new GetTitleWithProviderCommand
        {
            TitleId = titleId,
            TitleType = type
        };
        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<TitleRelationsDto>>(
            t => TitleRelationsDto.FromDomainModel(t),
            e => e.ToObjectResult());
    }
    
    [Tags("Titles")]
    [HttpGet("{type}/search")]
    public async Task<ActionResult<IReadOnlyList<TitleShortDto>>> GetSearchTyped(
        [FromRoute] string type,
        [FromQuery] string query,
        CancellationToken cancellationToken)
    {
        if (!IsValid(type)) return NotFound();

        var input = new GetSearchTitlesWithProviderCommand
        {
            Query = query,
            TitleType = type
        };
        
        var result = await sender.Send(input, cancellationToken);
        return result.Match<ActionResult<IReadOnlyList<TitleShortDto>>>(
            t => t.Select(TitleShortDto.FromDomainModel).ToList(),
            e => e.ToObjectResult());
    }
    
    [Tags("Titles")]
    [HttpGet("{type}/popular")]
    public async Task<ActionResult<IReadOnlyList<TitleShortDto>>> GetPopularTyped(
        [FromRoute] string type,
        CancellationToken cancellationToken)
    {
        if (!IsValid(type)) return NotFound();

        var input = new GetPopularTitlesWithProviderCommand
        {
            TitleType = type
        };
        
        var result = await sender.Send(input, cancellationToken);
        return result.Match<ActionResult<IReadOnlyList<TitleShortDto>>>(
            t => t.Select(TitleShortDto.FromDomainModel).ToList(),
            e => e.ToObjectResult());
    }
    
    [Tags("Titles")]
    [HttpGet("{type}/top-rated")]
    public async Task<ActionResult<IReadOnlyList<TitleShortDto>>> GetTopRatedTyped(
        [FromRoute] string type,
        CancellationToken cancellationToken)
    {
        if (!IsValid(type)) return NotFound();

        var input = new GetTopRatedTitlesWithProviderCommand
        {
            TitleType = type
        };
        
        var result = await sender.Send(input, cancellationToken);
        return result.Match<ActionResult<IReadOnlyList<TitleShortDto>>>(
            t => t.Select(TitleShortDto.FromDomainModel).ToList(),
            e => e.ToObjectResult());
    }
    
    [Tags("Titles")]
    [HttpGet("{type}/upcoming")]
    public async Task<ActionResult<IReadOnlyList<TitleShortDto>>> GetUpcomingTyped(
        [FromRoute] string type,
        CancellationToken cancellationToken)
    {
        if (!IsValid(type)) return NotFound();

        var input = new GetUpcomingTitlesWithProviderCommand
        {
            TitleType = type
        };
        
        var result = await sender.Send(input, cancellationToken);
        return result.Match<ActionResult<IReadOnlyList<TitleShortDto>>>(
            t => t.Select(TitleShortDto.FromDomainModel).ToList(),
            e => e.ToObjectResult());
    }

    [Tags("Episodes")]
    [HttpGet("{type}/episodes/{episodeId:guid}")]
    public async Task<ActionResult<EpisodeDto>> GetEpisodeByIdTyped(
        [FromRoute] string type,
        [FromRoute] Guid episodeId,
        CancellationToken cancellationToken)
    {
        if (!IsValidAndEpisodical(type)) return NotFound();

        var input = new GetEpisodeWithProviderCommand
        {
            EpisodeId = episodeId,
            TitleType = type
        };
        
        var result = await sender.Send(input, cancellationToken);
        return result.Match<ActionResult<EpisodeDto>>(
            ep => EpisodeDto.FromDomainModel(ep),
            e => e.ToObjectResult());
    }
    
    [Tags("Episodes")]
    [HttpGet("{type}/{titleId:guid}/episodes")]
    public async Task<ActionResult<IReadOnlyList<EpisodeShortDto>>> GetAllEpisodeByIdTyped(
        [FromRoute] string type,
        [FromRoute] Guid titleId,
        CancellationToken cancellationToken)
    {
        if (!IsValidAndEpisodical(type)) return NotFound();

        var input = new GetAllEpisodesByTitleWithProviderCommand
        {
            TitleId = titleId,
            TitleType = type
        };
        
        var result = await sender.Send(input, cancellationToken);
        
        return result.Match<ActionResult<IReadOnlyList<EpisodeShortDto>>>(
            ep => ep.Select(EpisodeShortDto.FromDomainModel).ToList(),
            e => e.ToObjectResult());
    }
    
    [Tags("Episodes")]
    [HttpGet("{type}/{titleId:guid}/episodes/{position}")]
    public async Task<ActionResult<EpisodeDto>> GetEpisodeByIdTyped(
        [FromRoute] string type,
        [FromRoute] Guid titleId,
        [FromRoute] int position,
        CancellationToken cancellationToken)
    {
        if (!IsValidAndEpisodical(type)) return NotFound();

        var input = new GetEpisodeByTitleAndPositionWithProviderCommand
        {
            TitleId = titleId,
            Position = position,
            TitleType = type
        };
        
        var result = await sender.Send(input, cancellationToken);
        return result.Match<ActionResult<EpisodeDto>>(
            ep => EpisodeDto.FromDomainModel(ep),
            e => e.ToObjectResult());
    }

    private bool IsValid(string type)
    {
        if (TitleType.Contains(type))
            return true;

        return false;
    }

    private bool IsValidAndEpisodical(string type)
    {
        TitleType[] validTypes = new[] { TitleType.Anime, TitleType.Series };
        if (IsValid(type) && validTypes.Contains(TitleType.From(type)))
            return true;
        
        return false;
    }
}