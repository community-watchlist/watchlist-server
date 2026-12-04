using FluentValidation;

namespace Application.Genres.Commands;

public class DeleteGenreCommandValidator : AbstractValidator<DeleteGenreCommand>
{
    public DeleteGenreCommandValidator()
    {
        RuleFor(g => g.GenreId).NotEmpty();
    }
}