using Application.Common.Interfaces.Repositories.Titles;
using Domain.Titles;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.Titles;

public class TitleGenreRepository(ApplicationDbContext context) : ITitleGenreRepository
{
    public async Task<IReadOnlyCollection<TitleGenre>> GetAllByTitleIdWithGenres(TitleId titleId, CancellationToken cancellationToken)
    {
        return await context.TitleGenres
            .Include(x => x.Genre)
            .Where(g => g.TitleId == titleId)
            .ToListAsync(cancellationToken);
    }

    public async Task<TitleGenre> Add(TitleGenre titleGenre, CancellationToken cancellationToken)
    {
        await context.TitleGenres.AddAsync(titleGenre, cancellationToken);
        return titleGenre;
    }

    public async Task Delete(TitleGenre titleGenre, CancellationToken cancellationToken)
    {
        context.TitleGenres.Remove(titleGenre);
    }

    public async Task SaveChanges(CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}