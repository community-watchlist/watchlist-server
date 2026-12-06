using Domain.Titles;

namespace Api.Dtos.Titles;

public record TitleRelationsDto(
    Guid Id,
    string Type,
    string Provider,
    string Title,
    DateTime? FetchedAt,
    List<Relation>? Relations)
{
    public static TitleRelationsDto FromDomainModel(Title title)
        => new(
            title.Id.Value,
            title.Type.ToString(),
            title.Provider,
            title.OriginalTitle,
            title.FetchedAt,
            title.Attributes?.Relations?.Select(Relation.FromDomainModel).ToList()
        );
}