using FluentValidation;

namespace Application.Genres.Commands;

public class UpdateGenreCommandValidator : AbstractValidator<UpdateGenreCommand>
{
    public UpdateGenreCommandValidator()
    {
        RuleFor(g => g.GenreId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(64);   
    }
}