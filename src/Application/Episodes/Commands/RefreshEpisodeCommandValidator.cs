using FluentValidation;

namespace Application.Episodes.Commands;

public class RefreshEpisodeCommandValidator : AbstractValidator<RefreshEpisodeCommand>
{
    public RefreshEpisodeCommandValidator()
    {
        RuleFor(x => x.EpisodeId).NotEmpty();
    }
}