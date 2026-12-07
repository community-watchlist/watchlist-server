using Domain.Languages;
using Domain.Users;
using Domain.Users.Attributes;

namespace Tests.Data.Users;

public static class TestAuthConstants
{
    public const string Scheme = "TestScheme";
    public const string DefaultClerkId = "user_test_default_clerk_id";
}

public static class UsersTestData
{
    public static User FirstTestUser() => User.New(
        id: UserId.New(),
        clerkId: TestAuthConstants.DefaultClerkId,
        role: UserRole.User,
        username: "test_user_1",
        displayName: "Test User One",
        email: "user1@example.com",
        bio: "First test user bio",
        languageCode: LanguageCode.English,
        attributes: UserAttributes.New(
            birthDate: "2000-05-15",
            website: "https://example.com",
            location: "Rivne, Ukraine"));

    public static User SecondTestUser() => User.New(
        id: UserId.New(),
        clerkId: "user_test_second_clerk_id",
        role: UserRole.User,
        username: "test_user_2",
        displayName: "Test User Two",
        email: "user2@example.com",
        bio: "Second test user bio",
        languageCode: LanguageCode.Ukrainian,
        attributes: UserAttributes.Empty());

    public static User ThirdTestUser() => User.New(
        id: UserId.New(),
        clerkId: "user_test_third_clerk_id",
        role: UserRole.User,
        username: "test_user_3",
        displayName: "Test User Three",
        email: "user3@example.com",
        bio: null,
        languageCode: LanguageCode.Spanish,
        attributes: UserAttributes.Empty());

    public static User AdminTestUser() => User.New(
        id: UserId.New(),
        clerkId: "user_test_admin_clerk_id",
        role: UserRole.Admin,
        username: "admin_user",
        displayName: "Admin User",
        email: "admin@example.com",
        bio: "Administrator",
        languageCode: LanguageCode.Japanese,
        attributes: UserAttributes.Empty());
}