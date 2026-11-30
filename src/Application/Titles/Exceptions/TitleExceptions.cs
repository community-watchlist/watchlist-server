using Domain.Titles;

namespace Application.Titles.Exceptions;

public abstract class TitleException(TitleId titleId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public TitleId TitleId { get; } = titleId;
}

public class TitleAlreadyExistsException(TitleId titleId)
    : TitleException(titleId, $"Title already exists under id {titleId}");
    
public class TitleNotFoundException(TitleId titleId)
    : TitleException(titleId, $"Title not found under id {titleId}");
    
public class TitleUnhadledException(TitleId titleId, Exception? innerException = null)
    : TitleException(titleId, $"Unhandled exception under id {titleId}", innerException); 