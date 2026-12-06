using Application.Titles.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class TitlePosterErrorFactory 
{
    public static ObjectResult ToObjectResult(this TitlePosterException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                TitlePosterAlreadyExistsException => StatusCodes.Status409Conflict,
                TitlePosterNotFoundException => StatusCodes.Status404NotFound,
                TitlePosterTitleNotFoundException => StatusCodes.Status404NotFound,
                TitlePosterUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Title Poster error handler is not implemented.")
            }
        };
    }
    
}