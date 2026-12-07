using Domain.Titles;
using Domain.Titles.Poster;

namespace Application.Titles.Exceptions;

public abstract class TitlePosterException(TitlePosterId titlePosterId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public TitlePosterId TitlePosterId { get; } = titlePosterId;
}

public class TitlePosterAlreadyExistsException(TitlePosterId titlePosterId)
    : TitlePosterException(titlePosterId, $"Title poster already exists under id {titlePosterId}");
    
public class TitlePosterNotFoundException(TitlePosterId titlePosterId)
    : TitlePosterException(titlePosterId, $"Title poster not found under id {titlePosterId}");

public class TitlePosterByTitleNotFoundException(TitlePosterId titlePosterId, TitleId titleId)
    : TitlePosterException(titlePosterId, $"Title poster not found for title under id {titleId}");

public class TitlePosterTitleNotFoundException(TitlePosterId titlePosterId, TitleId titleId)
    : TitlePosterException(titlePosterId, $"Title not found under id {titleId}");

public class TitlePosterUnhandledException(TitlePosterId titlePosterId, Exception? innerException = null)
    : TitlePosterException(titlePosterId, $"Unhandled exception under id {titlePosterId}", innerException); 