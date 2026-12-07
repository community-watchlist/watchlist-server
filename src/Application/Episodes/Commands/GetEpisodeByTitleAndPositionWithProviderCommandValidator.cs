using Domain.Titles;
using FluentValidation;

namespace Application.Episodes.Commands;

public class GetEpisodeByTitleAndPositionWithProviderCommandValidator : AbstractValidator<GetEpisodeByTitleAndPositionWithProviderCommand>
{
    public GetEpisodeByTitleAndPositionWithProviderCommandValidator()
    {
        RuleFor(x => x.TitleId).NotEmpty();
        RuleFor(x => x.Position).NotEmpty().GreaterThan(0);
        RuleFor(x => x.TitleType)
            .Must(TitleType.Contains)
            .WithMessage("Title type must be one of the allowed values");
    }
}