namespace Social.Tests.Integration.Seeds;

internal static class SocialSeed
{
    public static object[] All => [.. BlogSeed.All, .. PreparedTourBlogSeed.All, .. ClubSeed.All, .. ClubOutingSeed.All, .. ChatSeed.All, .. ConversationSeed.All];
}
