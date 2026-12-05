using Application.Titles.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class TitleErrorFactory 
{
    public static ObjectResult ToObjectResult(this TitleException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                TitleAlreadyExistsException => StatusCodes.Status409Conflict,
                TitleNotFoundException => StatusCodes.Status404NotFound,
                TitleCouldNotBeFetched => StatusCodes.Status503ServiceUnavailable,
                TitlesCouldNotBeFetched => StatusCodes.Status503ServiceUnavailable,
                TitleUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Title error handler is not implemented.")
            }
        };
    }
    
}