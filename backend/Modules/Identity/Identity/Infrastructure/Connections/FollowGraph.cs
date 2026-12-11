using Identity.Core.Connections;
using Identity.Core.Following;
using Neo4j.Driver;

namespace Identity.Infrastructure.Connections;

// Keeps the accepted follows in Neo4j as (:User {id})-[:FOLLOWS {since}]->(:User {id}), from follower to followed.
// PostgreSQL stays the record of every follow request, so the graph can always be rebuilt from it.
internal sealed class FollowGraph
{
    private readonly IDriver _driver;

    public FollowGraph(IDriver driver)
    {
        _driver = driver;
    }

    public async Task AddFollowsAsync(List<FollowRequest> acceptedRequests)
    {
        if (acceptedRequests.Count == 0)
        {
            return;
        }

        // A request accepted before the graph existed has no moment of acceptance, so the moment it is copied stands in for it.
        var follows = acceptedRequests.Select(request => new Dictionary<string, object>
        {
            ["followerId"] = request.SenderId.ToString(),
            ["followedId"] = request.RecipientId.ToString(),
            ["since"] = request.AcceptedAt ?? DateTime.UtcNow
        }).ToList();

        await using var session = _driver.AsyncSession();
        var cursor = await session.RunAsync(
            @"UNWIND $follows AS follow
              MERGE (follower:User {id: follow.followerId})
              MERGE (followed:User {id: follow.followedId})
              MERGE (follower)-[relationship:FOLLOWS]->(followed)
              SET relationship.since = follow.since",
            new { follows });
        await cursor.ConsumeAsync();
    }

    public async Task RemoveFollowsAsync(List<FollowRequest> endedRequests)
    {
        if (endedRequests.Count == 0)
        {
            return;
        }

        var follows = endedRequests.Select(request => new Dictionary<string, object>
        {
            ["followerId"] = request.SenderId.ToString(),
            ["followedId"] = request.RecipientId.ToString()
        }).ToList();

        await using var session = _driver.AsyncSession();
        var cursor = await session.RunAsync(
            @"UNWIND $follows AS follow
              MATCH (:User {id: follow.followerId})-[relationship:FOLLOWS]->(:User {id: follow.followedId})
              DELETE relationship",
            new { follows });
        await cursor.ConsumeAsync();
    }

    // Empties the graph, so that it can be rebuilt from PostgreSQL.
    public async Task RemoveAllFollowsAsync()
    {
        await using var session = _driver.AsyncSession();
        var cursor = await session.RunAsync("MATCH (user:User) DETACH DELETE user");
        await cursor.ConsumeAsync();
    }

    public async Task<bool> HasFollowsAsync()
    {
        await using var session = _driver.AsyncSession();
        var cursor = await session.RunAsync("MATCH ()-[relationship:FOLLOWS]->() RETURN count(relationship) > 0 AS hasFollows");
        var record = await cursor.SingleAsync();
        return record["hasFollows"].As<bool>();
    }

    // The users who follow the user, each with whether the user follows them back.
    public async Task<List<(Guid UserId, bool IsMutual)>> GetFollowersAsync(Guid userId)
    {
        await using var session = _driver.AsyncSession();
        var cursor = await session.RunAsync(
            @"MATCH (follower:User)-[:FOLLOWS]->(user:User {id: $userId})
              RETURN follower.id AS id, EXISTS { (user)-[:FOLLOWS]->(follower) } AS isMutual",
            new { userId = userId.ToString() });
        var records = await cursor.ToListAsync();
        return records.Select(record => (Guid.Parse(record["id"].As<string>()), record["isMutual"].As<bool>())).ToList();
    }

    // The users the user follows, each with whether they follow the user back.
    public async Task<List<(Guid UserId, bool IsMutual)>> GetFollowingAsync(Guid userId)
    {
        await using var session = _driver.AsyncSession();
        var cursor = await session.RunAsync(
            @"MATCH (user:User {id: $userId})-[:FOLLOWS]->(followed:User)
              RETURN followed.id AS id, EXISTS { (followed)-[:FOLLOWS]->(user) } AS isMutual",
            new { userId = userId.ToString() });
        var records = await cursor.ToListAsync();
        return records.Select(record => (Guid.Parse(record["id"].As<string>()), record["isMutual"].As<bool>())).ToList();
    }

    // The people followed by those the user follows, each with how many of the user's followed people follow them,
    // from the most such connections. Leaves out the user, the people the user already follows, and the excluded users.
    public async Task<List<(Guid UserId, int MutualConnections)>> GetSuggestionsAsync(
        Guid userId, List<Guid> excludedUserIds, int limit)
    {
        await using var session = _driver.AsyncSession();
        var cursor = await session.RunAsync(
            @"MATCH (user:User {id: $userId})-[:FOLLOWS]->(followed:User)-[:FOLLOWS]->(suggested:User)
              WHERE suggested <> user
                AND NOT EXISTS { (user)-[:FOLLOWS]->(suggested) }
                AND NOT suggested.id IN $excludedIds
              RETURN suggested.id AS id, count(followed) AS mutualConnections
              ORDER BY mutualConnections DESC
              LIMIT $limit",
            new
            {
                userId = userId.ToString(),
                excludedIds = excludedUserIds.Select(id => id.ToString()).ToList(),
                limit
            });
        var records = await cursor.ToListAsync();
        return records.Select(record =>
            (Guid.Parse(record["id"].As<string>()), record["mutualConnections"].As<int>())).ToList();
    }

    public async Task<FollowCountsDto> GetFollowCountsAsync(Guid userId)
    {
        await using var session = _driver.AsyncSession();
        var cursor = await session.RunAsync(
            @"OPTIONAL MATCH (follower:User)-[:FOLLOWS]->(:User {id: $userId})
              WITH count(follower) AS followers
              OPTIONAL MATCH (:User {id: $userId})-[:FOLLOWS]->(followed:User)
              RETURN followers, count(followed) AS following",
            new { userId = userId.ToString() });
        var record = await cursor.SingleAsync();
        return new FollowCountsDto(record["followers"].As<int>(), record["following"].As<int>());
    }
}
