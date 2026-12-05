using Domain.Users;

namespace Application.Users.Exceptions;

public abstract class UserException(UserId userId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public UserId UserId { get; } = userId;
}

public class UserNotFoundException(UserId userId) 
    : UserException(userId, $"User with id {userId} not found");

public class UserAlreadyExistsException(UserId userId, string identifier)
    : UserException(userId, $"User with identifier '{identifier}' already exists");

public class UserPictureNotFoundException(UserId userId) 
    : UserException(userId, $"User picture with id {userId} not found");

public class UserBannerNotFoundException(UserId userId) 
    : UserException(userId, $"User banner with id {userId} not found");

public class UserUnhandledException(UserId userId, Exception innerException) 
    : UserException(userId, $"Unhandled exception for user with id {userId}", innerException);

public class CannotChangeOwnRoleException(UserId userId)
    : UserException(userId, $"User {userId} cannot change their own role");

public class CannotDeleteOwnAccountException(UserId userId)
    : UserException(userId, $"User {userId} cannot delete their own account");

public class UserIsNotDeletedException(UserId userId)
    : UserException(userId, $"User {userId} is not deleted");
