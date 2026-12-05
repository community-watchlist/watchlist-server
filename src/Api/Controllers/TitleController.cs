using Api.Dtos.Titles;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries.Titles;
using Application.Titles.Commands;
using Domain.Titles;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;


[Route("titles")]
[ApiController]
public class TitleController(ISender sender, ITitleQueries titleQueries) : ControllerBase
{
    [Tags("Titles")]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TitleShortDto>>> GetAll(CancellationToken cancellationToken)
    {
        var titles = await titleQueries.GetAll(null, cancellationToken);
        return titles.Select(TitleShortDto.FromDomainModel).ToList();
    }
    
    [Tags("Titles")]
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TitleDto>> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var title = await titleQueries.GetById(new TitleId(id), null, cancellationToken);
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
        var parsedType = ParseType(type);
        if (parsedType == null) return NotFound();
        
        var titles = await titleQueries.GetAll(parsedType, cancellationToken);
        return titles.Select(TitleShortDto.FromDomainModel).ToList();
    }
    
    [Tags("Titles")]
    [HttpGet("{type}/{id:guid}")]
    public async Task<ActionResult<TitleDto>> GetByIdTyped(
        [FromRoute] string type,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var parsedType = ParseType(type);
        if (parsedType == null) return NotFound();
        
        var title = await titleQueries.GetById(new TitleId(id), parsedType, cancellationToken);
        return title.Match<ActionResult<TitleDto>>(
            t => TitleDto.FromDomainModel(t),
            () => NotFound());
    }
    
    [Tags("Titles")]
    [HttpGet("{type}/{id:guid}/details")]
    public async Task<ActionResult<TitleDetailsDto>> GetByIdWithDetailsTyped(
        [FromRoute] string type,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var parsedType = ParseType(type);
        if (parsedType == null) return NotFound();
        
        var input = new GetTitleWithProviderCommand
        {
            TitleId = id,
            TitleType = type
        };
        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<TitleDetailsDto>>(
            t => TitleDetailsDto.FromDomainModel(t),
            e => e.ToObjectResult());
    }
    
    [Tags("Titles")]
    [HttpGet("{type}/{id:guid}/links")]
    public async Task<ActionResult<TitleLinksDto>> GetByIdWithLinksTyped(
        [FromRoute] string type,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var parsedType = ParseType(type);
        if (parsedType == null) return NotFound();
        
        var input = new GetTitleWithProviderCommand
        {
            TitleId = id,
            TitleType = type
        };
        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<TitleLinksDto>>(
            t => TitleLinksDto.FromDomainModel(t),
            e => e.ToObjectResult());
    }
    
    [Tags("Titles")]
    [HttpGet("{type}/{id:guid}/relations")]
    public async Task<ActionResult<TitleRelationsDto>> GetByIdWithRelationsTyped(
        [FromRoute] string type,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var parsedType = ParseType(type);
        if (parsedType == null) return NotFound();
        
        var input = new GetTitleWithProviderCommand
        {
            TitleId = id,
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
        var parsedType = ParseType(type);
        if (parsedType == null) return NotFound();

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
        var parsedType = ParseType(type);
        if (parsedType == null) return NotFound();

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
        var parsedType = ParseType(type);
        if (parsedType == null) return NotFound();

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
        var parsedType = ParseType(type);
        if (parsedType == null) return NotFound();

        var input = new GetUpcomingTitlesWithProviderCommand
        {
            TitleType = type
        };
        
        var result = await sender.Send(input, cancellationToken);
        return result.Match<ActionResult<IReadOnlyList<TitleShortDto>>>(
            t => t.Select(TitleShortDto.FromDomainModel).ToList(),
            e => e.ToObjectResult());
    }

    private TitleType? ParseType(string type)
    {
        if (!TitleType.Contains(type))
        {
            return null;
        }

        return TitleType.From(type);
    }
}