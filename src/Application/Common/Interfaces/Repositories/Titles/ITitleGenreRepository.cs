using Domain.Titles;

namespace Application.Common.Interfaces.Repositories.Titles;

public interface ITitleGenreRepository
{
    Task<IReadOnlyCollection<TitleGenre>> GetAllByTitleIdWithGenres(TitleId titleId, CancellationToken cancellationToken);
    Task<TitleGenre> Add(TitleGenre titleGenre, CancellationToken cancellationToken);
    Task Delete(TitleGenre titleGenre, CancellationToken cancellationToken);
    Task SaveChanges(CancellationToken cancellationToken);
}