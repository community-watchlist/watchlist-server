using Domain.Users;
using Domain.Users.Attributes;

namespace Api.Dtos.Users;

public record UserDto(
    Guid? Id,
    string ClerkId,
    string Role,
    string Username,
    string? DisplayName,
    string Email,
    string? Bio,
    string LanguageCode,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? LastSeenAt,
    UserAttributesDto? Attributes,
    UserPictureDto? Picture,
    UserBannerDto? Banner)
{
    public static UserDto FromDomainModel(User user)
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

public record UserAttributesDto(
    string? BirthDate,
    string? Website,
    string? Location)
{
    public static UserAttributesDto FromDomainModel(UserAttributes attributes)
        => new(attributes.BirthDate, attributes.Website, attributes.Location);

    public static UserAttributes ToDomainModel(UserAttributesDto attributes)
        => UserAttributes.New(attributes.BirthDate, attributes.Website, attributes.Location);
}

public record UpdateUserDto(
    string Username,
    string? DisplayName,
    string Email,
    string? Bio,
    string LanguageCode,
    UserAttributesDto? Attributes);