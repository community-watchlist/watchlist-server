using Domain.Users.UserScores;

namespace Api.Dtos.Users;

public record UserScoreEpisodeDto(
    Guid UserId,
    Guid EpisodeId,
    float Score)
{
    public static UserScoreEpisodeDto FromDomainModel(UserScoreEpisode score)
        => new(
            UserId: score.UserId.Value,
            EpisodeId: score.EpisodeId.Value,
            Score: score.Score);

    public record UpdateUserScoreEpisodeDto(float Score);
}