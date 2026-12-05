using Application.Common.Exceptions;
using Domain.Episodes;
using Domain.Titles;

namespace Application.Episodes.Exceptions;

public abstract class EpisodeException(EpisodeId episodeId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public EpisodeId EpisodeId { get; } = episodeId;
}

public class EpisodeAlreadyExistsException(EpisodeId episodeId)
    : EpisodeException(episodeId, $"Episode already exists under id {episodeId}");
    
public class EpisodeNotFoundException(EpisodeId episodeId)
    : EpisodeException(episodeId, $"Episode not found under id {episodeId}");

public class EpisodeTitleNotFoundException(EpisodeId episodeId, TitleId titleId) 
    : EpisodeException(episodeId, $"Title not found under id {titleId}");

public class EpisodeCouldNotBeFetched(EpisodeId episodeId, string externalId, string provider, ProviderException? innerException = null)
    : EpisodeException(episodeId, $"Episode couldn't be fetched from '{provider}' under external id '{externalId}'", innerException);

public class EpisodesCouldNotBeFetched(EpisodeId episodeId, ProviderException exception)
    : EpisodeException(episodeId, $"Episodes couldn't be fetched: {exception.Message}");
    
public class EpisodeUnhandledException(EpisodeId episodeId, Exception? innerException = null)
    : EpisodeException(episodeId, $"Unhandled exception under id {episodeId}", innerException); 