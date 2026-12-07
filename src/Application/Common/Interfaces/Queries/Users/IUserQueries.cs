using Domain.Users;
using LanguageExt;

namespace Application.Common.Interfaces.Queries.Users;

public interface IUserQueries
{
    Task<IReadOnlyList<User>> GetAllForAdmin(CancellationToken cancellationToken);
    Task<Option<User>> GetByIdForAdmin(UserId id, CancellationToken cancellationToken);
    Task<Option<User>> GetByUsernameForAdmin(string username, CancellationToken cancellationToken);
    Task<Option<User>> GetById(UserId id, CancellationToken cancellationToken);
    Task<Option<User>> GetByClerkId(string clerkId, CancellationToken cancellationToken);
    Task<Option<User>> GetByClerkIdWithDeleted(string clerkId, CancellationToken cancellationToken);
    Task<Option<User>> GetByUsername(string username, CancellationToken cancellationToken);
}