using Application.Users.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class UserScoreErrorFactory
{
    public static ObjectResult ToObjectResult(this UserScoreException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                UserScoreUserNotFoundException or
                    UserScoreTitleNotFoundException or
                    UserScoreEpisodeNotFoundException => StatusCodes.Status404NotFound,
                UserScoreUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("User score error handler is not implemented.")
            }
        };
    }
}