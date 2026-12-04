using Domain.Genres;

namespace Api.Dtos.Genres;

public record GenreDto(
    Guid Id,
    string Name,
    DateTime CreatedAt)
{
    public static GenreDto FromDomainModel(Genre genre)
        => new(
            genre.Id.Value,
            genre.OriginalName,
            genre.CreatedAt);
}

public record CreateGenreDto(
    string Name
);

public record UpdateGenreDto(
    Guid Id,
    string Name
);