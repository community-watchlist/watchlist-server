using Application.Episodes.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class EpisodeErrorFactory 
{
    public static ObjectResult ToObjectResult(this EpisodeException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                EpisodeAlreadyExistsException => StatusCodes.Status409Conflict,
                EpisodeTitleNotFoundException => StatusCodes.Status404NotFound,
                EpisodeNotFoundException => StatusCodes.Status404NotFound,
                EpisodeCouldNotBeFetched => StatusCodes.Status503ServiceUnavailable,
                EpisodesCouldNotBeFetched => StatusCodes.Status503ServiceUnavailable,
                EpisodeUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Episode error handler is not implemented.")
            }
        };
    }
    
}