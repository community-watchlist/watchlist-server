using Application.Watchlists.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class WatchlistErrorFactory
{
    public static ObjectResult ToObjectResult(this WatchlistException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                WatchlistItemAlreadyExistsException => StatusCodes.Status409Conflict,
                WatchlistNotFoundException or
                    WatchlistBannerNotFoundException or
                    WatchlistTitleNotFoundException or
                    WatchlistItemNotFoundException => StatusCodes.Status404NotFound,
                WatchlistUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Watchlist error handler is not implemented.")
            }
        };
    }
}