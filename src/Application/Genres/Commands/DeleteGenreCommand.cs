using Application.Common.Interfaces.Repositories.Genres;
using Application.Genres.Exceptions;
using Domain.Genres;
using LanguageExt;
using MediatR;

namespace Application.Genres.Commands;

public record DeleteGenreCommand : IRequest<Either<GenreException, Genre>>
{
    public required Guid GenreId { get; init; }
}

public class DeleteGenreCommandHandler(
    IGenreRepository genreRepository)
    : IRequestHandler<DeleteGenreCommand, Either<GenreException, Genre>>
{
    public async Task<Either<GenreException, Genre>> Handle(
        DeleteGenreCommand request,
        CancellationToken cancellationToken)
    {
        var genreId = new GenreId(request.GenreId);
        var genre = await genreRepository.GetById(genreId, cancellationToken);

        return await genre.MatchAsync(
            g => DeleteEntity(g, cancellationToken),
            () => new GenreNotFoundException(genreId));
    }
    
    private async Task<Either<GenreException, Genre>> DeleteEntity(
        Genre genre,
        CancellationToken cancellationToken)
    {
        try
        {
            await genreRepository.Delete(genre, cancellationToken);
            await genreRepository.SaveChanges(cancellationToken);
            return genre;
        }
        catch (Exception exception)
        {
            throw new GenreUnhandledException(GenreId.Empty(), exception);
        }
    }
}