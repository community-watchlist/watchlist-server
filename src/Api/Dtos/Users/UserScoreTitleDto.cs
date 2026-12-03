using Domain.Users.UserScores;

namespace Api.Dtos.Users;

public record UserScoreTitleDto(
    Guid UserId,
    Guid TitleId,
    float Score)
{
    public static UserScoreTitleDto FromDomainModel(UserScoreTitle score)
        => new(
            UserId: score.UserId.Value,
            TitleId: score.TitleId.Value,
            Score: score.Score);

    public record UpdateUserScoreTitleDto(float Score);
}