using Domain.Episodes;
using Domain.Titles;
using Domain.Users;

namespace Application.Users.Exceptions;

public abstract class UserScoreException(UserId userId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public UserId UserId { get; } = userId;
}

public class UserScoreUserNotFoundException(UserId userId)
    : UserScoreException(userId, $"User with id {userId} not found");

public class UserScoreTitleNotFoundException(UserId userId, TitleId titleId)
    : UserScoreException(userId, $"Title with id {titleId} not found");

public class UserScoreEpisodeNotFoundException(UserId userId, EpisodeId episodeId)
    : UserScoreException(userId, $"Episode with id {episodeId} not found");

public class UserScoreTitleRecordNotFoundException(UserId userId, TitleId titleId)
    : UserScoreException(userId, $"Score for user {userId} and title {titleId} not found");

public class UserScoreEpisodeRecordNotFoundException(UserId userId, EpisodeId episodeId)
    : UserScoreException(userId, $"Score for user {userId} and episode {episodeId} not found");

public class UserScoreUnhandledException(UserId userId, Exception innerException)
    : UserScoreException(userId, $"Unhandled exception for user score under user id {userId}", innerException);