using FluentValidation;

namespace Application.Episodes.Commands;

public class DeleteEpisodeCommandValidator : AbstractValidator<DeleteEpisodeCommand>
{
    public DeleteEpisodeCommandValidator()
    {
        RuleFor(x => x.EpisodeId).NotEmpty();
    }
}