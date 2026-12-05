using FluentValidation;

namespace Application.Titles.Commands.TitlePosters;

public class UpdateTitlePosterCommandValidator : AbstractValidator<UpdateTitlePosterCommand>
{
    public UpdateTitlePosterCommandValidator()
    {
        RuleFor(x => x.TitlePosterId).NotEmpty();
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(255);
    }
}