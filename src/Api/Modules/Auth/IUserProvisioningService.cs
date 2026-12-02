using Domain.Users;
using LanguageExt;

namespace Api.Modules.Auth;

public interface IUserProvisioningService
{
    Task<Option<User>> GetOrCreateAsync(string clerkId, CancellationToken cancellationToken);
}
