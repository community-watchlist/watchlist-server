using FluentValidation;

namespace Application.Titles.Commands.TitlePosters;

public class DeleteTitlePosterCommandValidator : AbstractValidator<DeleteTitlePosterCommand>
{
    public DeleteTitlePosterCommandValidator()
    {
        RuleFor(x => x.TitlePosterId).NotEmpty();
    }
}