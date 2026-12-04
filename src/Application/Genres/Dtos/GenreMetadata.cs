using Domain.Genres;

namespace Application.Genres.Dtos;

public record GenreMetadata(
    string ExternalId,
    string Provider,
    string Name
)
{
    public static Genre ToDomainModel(GenreMetadata metadata)
        => Genre.New(
            id: GenreId.New(),
            originalName: metadata.Name);
}