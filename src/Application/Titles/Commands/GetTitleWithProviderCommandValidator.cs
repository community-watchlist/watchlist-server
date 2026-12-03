using Domain.Titles;
using FluentValidation;

namespace Application.Titles.Commands;

public class GetTitleWithProviderCommandValidator : AbstractValidator<GetTitleWithProviderCommand>
{
    public GetTitleWithProviderCommandValidator()
    {
        RuleFor(x => x.TitleId).NotEmpty();
        RuleFor(x => x.TitleType)
            .Must(TitleType.Contains)
            .WithMessage("Title type must be one of the allowed values");
    }
}