using Domain.Titles;
using FluentValidation;

namespace Application.Titles.Commands.TitlePosters;

public class CreateTitlePosterCommandValidator : AbstractValidator<CreateTitlePosterCommand>
{
    public CreateTitlePosterCommandValidator()
    {
        RuleFor(x => x.TitleId).NotEmpty();
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(255);
    }
}