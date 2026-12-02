using Domain.Titles;
using FluentValidation;

namespace Application.Titles.Commands;

public class GetTopRatedTitlesWithProviderCommandValidator : AbstractValidator<GetTopRatedTitlesWithProviderCommand>
{
    public GetTopRatedTitlesWithProviderCommandValidator()
    {
        RuleFor(x => x.TitleType)
            .Must(TitleType.Contains)
            .WithMessage("Title type must be one of the allowed values");
    }
}