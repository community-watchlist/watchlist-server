using Domain.Titles;
using FluentValidation;

namespace Application.Episodes.Commands;

public class GetEpisodeWithProviderCommandValidator : AbstractValidator<GetEpisodeWithProviderCommand>
{
    public GetEpisodeWithProviderCommandValidator()
    {
        RuleFor(x => x.EpisodeId).NotEmpty();
        RuleFor(x => x.TitleType)
            .Must(TitleType.Contains)
            .WithMessage("Title type must be one of the allowed values");
    }
}