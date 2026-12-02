using Domain.Titles;
using FluentValidation;

namespace Application.Titles.Commands;

public class SearchTitleWithProviderCommandValidator : AbstractValidator<SearchTitleWithProviderCommand>
{
    public SearchTitleWithProviderCommandValidator()
    {
        RuleFor(x => x.Query).NotEmpty().MaximumLength(255);
        RuleFor(x => x.TitleType)
            .Must(TitleType.Contains)
            .WithMessage("Title type must be one of the allowed values");
    }
}