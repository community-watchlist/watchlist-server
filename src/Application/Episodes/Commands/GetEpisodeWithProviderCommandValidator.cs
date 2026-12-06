using FluentValidation;

namespace Application.Episodes.Commands;

public class GetEpisodeWithProviderCommandValidator : AbstractValidator<GetEpisodeWithProviderCommand>
{
    public GetEpisodeWithProviderCommandValidator()
    {
        RuleFor(x => x.EpisodeId).NotEmpty();
    }
}