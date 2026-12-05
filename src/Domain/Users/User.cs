using Domain.Languages;
using Domain.Users.Attributes;
using Domain.Users.UserScores;
using Domain.Users.Banner;
using Domain.Users.Picture;
using Domain.Watchlists;

namespace Domain.Users;

public class User
{
    public UserId Id { get; }
    public string ClerkId { get; private set; }
    public UserRole Role { get; private set; }
    public string Username { get; private set; }
    public string? DisplayName { get; private set; }
    public string Email { get; private set; }
    public string? Bio { get; private set; }
    public LanguageCode LanguageCode { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }
    public DateTime? LastSeenAt { get; private set; }
    public UserAttributes? Attributes { get; private set; }
    
    public ICollection<UserScoreTitle>? UserScoreTitles { get; } = null;
    public ICollection<UserScoreEpisode>? UserScoreEpisodes { get; } = null;
    public Language? Language { get; } = null;
    public UserPicture? Picture { get; } = null;
    public UserBanner? Banner { get; } = null;
    public Watchlist? Watchlist { get; } = null;
    
    private User(UserId id, 
        string clerkId, 
        UserRole role, 
        string username, 
        string? displayName, 
        string email, 
        string? bio, 
        LanguageCode languageCode,
        DateTime createdAt)
    {
        Id = id;
        ClerkId = clerkId;
        Role = role;
        Username = username;
        DisplayName = displayName;
        Email = email;
        Bio = bio;
        LanguageCode = languageCode;
        CreatedAt = createdAt;
    }
    
    public static User New(
        UserId id, 
        string clerkId, 
        UserRole role, 
        string username, 
        string? displayName, 
        string email, 
        string? bio, 
        LanguageCode languageCode,
        UserAttributes? attributes)
    => new(id, 
        clerkId, 
        role, 
        username, 
        displayName, 
        email, 
        bio,
        languageCode, 
        DateTime.UtcNow)
    {
        Attributes = attributes
    };
    
    public void Update(
        string username, 
        string? displayName, 
        string email, 
        string? bio, 
        LanguageCode languageCode,
        UserAttributes? attributes)
    {
        Username = username;
        DisplayName = displayName;
        Email = email;
        Bio = bio;
        LanguageCode = languageCode;
        Attributes = attributes;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void UpdateRole(UserRole role)
    {
        Role = role;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void UpdateLastSeen()
    {
        LastSeenAt = DateTime.UtcNow;
    }
    
    public void SoftDelete()
    {
        DeletedAt = DateTime.UtcNow;
    }
    
    public void Restore()
    {
        DeletedAt = null;
        UpdatedAt = DateTime.UtcNow;
    }
}