using Application.Common.Interfaces.Repositories.Genres;
using Application.Genres.Exceptions;
using Domain.Genres;
using LanguageExt;
using MediatR;

namespace Application.Genres.Commands;

public record CreateGenreCommand : IRequest<Either<GenreException, Genre>>
{
    public required string Name { get; init; }
}

public class CreateGenreCommandHandler(
    IGenreRepository genreRepository)
    : IRequestHandler<CreateGenreCommand, Either<GenreException, Genre>>
{
    public async Task<Either<GenreException, Genre>> Handle(
        CreateGenreCommand request,
        CancellationToken cancellationToken)
    {
        var genre = await genreRepository.GetByName(request.Name, cancellationToken);

        return await genre.MatchAsync(
            g => new GenreAlreadyExistsException(g.Id),
            () => CreateEntity(request, cancellationToken));
    }
    
    private async Task<Either<GenreException, Genre>> CreateEntity(
        CreateGenreCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var newGenre = Genre.New(
                GenreId.New(),
                request.Name);
            
            var addedGenre = await genreRepository.Add(newGenre, cancellationToken);
            await genreRepository.SaveChanges(cancellationToken);
            return addedGenre;
        }
        catch (Exception exception)
        {
            throw new GenreUnhandledException(GenreId.Empty(), exception);
        }
    }
}