using FluentValidation;

namespace Application.Users.Commands.UserScores.UserScoreEpisodes;

public class DeleteUserScoreEpisodeCommandValidator : AbstractValidator<DeleteUserScoreEpisodeCommand>
{
    public DeleteUserScoreEpisodeCommandValidator()
    {
        RuleFor(x => x.EpisodeId)
            .NotEmpty()
            .WithMessage("Title id is required");
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User id is required");
    }
}