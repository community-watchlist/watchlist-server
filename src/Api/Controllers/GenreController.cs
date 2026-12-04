using Api.Dtos.Genres;
using Application.Common.Interfaces.Queries.Genres;
using Domain.Genres;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("genres")]
[ApiController]
public class GenreController(IGenreQueries genreQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GenreDto>>> GetAll(CancellationToken cancellationToken)
    {
        var genres = await genreQueries.GetAll(cancellationToken);
        return genres.Select(GenreDto.FromDomainModel).ToList();
    }
    
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GenreDto>> GetGenre(Guid id, CancellationToken cancellationToken)
    {
        var genre = await genreQueries.GetById(new GenreId(id), cancellationToken);
        
        return genre.Match<ActionResult<GenreDto>>(
            g => GenreDto.FromDomainModel(g),
            () => NotFound());
    }
}