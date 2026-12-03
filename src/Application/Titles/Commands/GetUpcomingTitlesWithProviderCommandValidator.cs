using Domain.Titles;
using FluentValidation;

namespace Application.Titles.Commands;

public class GetUpcomingTitlesWithProviderCommandValidator : AbstractValidator<GetUpcomingTitlesWithProviderCommand>
{
    public GetUpcomingTitlesWithProviderCommandValidator()
    {
        RuleFor(x => x.TitleType)
            .Must(TitleType.Contains)
            .WithMessage("Title type must be one of the allowed values");
    }
}