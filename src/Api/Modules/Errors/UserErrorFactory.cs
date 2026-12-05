using Application.Users.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class UserErrorFactory 
{
    public static ObjectResult ToObjectResult(this UserException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                UserAlreadyExistsException => StatusCodes.Status409Conflict,
                UserNotFoundException or
                    UserPictureNotFoundException or
                    UserBannerNotFoundException => StatusCodes.Status404NotFound,
                CannotChangeOwnRoleException or
                    CannotDeleteOwnAccountException or
                    UserIsNotDeletedException => StatusCodes.Status400BadRequest,
                UserUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("User error handler is not implemented.")
            }
        };
    }
    
}