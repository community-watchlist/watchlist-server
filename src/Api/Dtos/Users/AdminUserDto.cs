using Domain.Users;

namespace Api.Dtos.Users;

public record AdminUserDto(
    Guid Id,
    string ClerkId,
    string Role,
    string Username,
    string? DisplayName,
    string Email,
    string? Bio,
    string LanguageCode,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? DeletedAt,
    DateTime? LastSeenAt,
    UserAttributesDto? Attributes,
    UserPictureDto? Picture,
    UserBannerDto? Banner)
{
    public static AdminUserDto FromDomainModel(User user)
        => new(
            Id: user.Id.Value,
            ClerkId: user.ClerkId,
            Role: user.Role.ToString(),
            Username: user.Username,
            DisplayName: user.DisplayName,
            Email: user.Email,
            Bio: user.Bio,
            LanguageCode: user.LanguageCode.ToString(),
            CreatedAt: user.CreatedAt,
            UpdatedAt: user.UpdatedAt,
            DeletedAt: user.DeletedAt,
            LastSeenAt: user.LastSeenAt,
            Attributes: user.Attributes is not null
                ? UserAttributesDto.FromDomainModel(user.Attributes)
                : null,
            Picture: user.Picture is not null
                ? UserPictureDto.FromDomainModel(user.Picture)
                : null,
            Banner: user.Banner is not null
                ? UserBannerDto.FromDomainModel(user.Banner)
                : null);
}

public record UpdateUserRoleDto(string Role);