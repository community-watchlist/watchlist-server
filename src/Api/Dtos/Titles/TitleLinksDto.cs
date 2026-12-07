using Domain.Titles;

namespace Api.Dtos.Titles;

public record TitleLinksDto(
    Guid Id,
    string Type,
    string Provider,
    string Title,
    DateTime? FetchedAt,
    List<Link>? AlternativeLinks,
    List<Link>? SocialLinks,
    List<Link>? StreamingLinks)
{
    public static TitleLinksDto FromDomainModel(Title title)
        => new(
            title.Id.Value,
            title.Type.ToString(),
            title.Provider,
            title.OriginalTitle,
            title.FetchedAt,
            title.Attributes?.AlternativeLinks?.Select(Link.FromDomainModel).ToList(),
            title.Attributes?.SocialLinks?.Select(Link.FromDomainModel).ToList(),
            title.Attributes?.StreamingLinks?.Select(Link.FromDomainModel).ToList()
        );
}