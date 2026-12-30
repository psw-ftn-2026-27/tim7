using Neo4j.Driver;
using Npgsql;

namespace Host.Api.Health;

public sealed class HealthQueries
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(3);

    private readonly IConfiguration _configuration;
    private readonly IDriver _neo4j;
    private readonly ILogger<HealthQueries> _logger;

    public HealthQueries(IConfiguration configuration, IDriver neo4j, ILogger<HealthQueries> logger)
    {
        _configuration = configuration;
        _neo4j = neo4j;
        _logger = logger;
    }

    public async Task<HealthDto> GetHealthAsync()
    {
        var answers = await Task.WhenAll(
            AnswersAsync("PostgreSQL", AskPostgresAsync),
            AnswersAsync("Neo4j", AskNeo4jAsync));

        return new HealthDto(ReadVersion(), answers.All(answered => answered));
    }

    // The reason stays in the server log, because the caller may be anyone.
    private async Task<bool> AnswersAsync(string database, Func<Task> ask)
    {
        try
        {
            await ask().WaitAsync(Timeout);
            return true;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Health check: {Database} did not answer.", database);
            return false;
        }
    }

    private async Task AskPostgresAsync()
    {
        await using var connection = new NpgsqlConnection(_configuration.GetConnectionString("Database"));
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand("SELECT 1", connection);
        await command.ExecuteScalarAsync();
    }

    private async Task AskNeo4jAsync()
    {
        await using var session = _neo4j.AsyncSession();
        var cursor = await session.RunAsync("RETURN 1");
        await cursor.ConsumeAsync();
    }

    // The pipeline writes the commit into the image (backend/Dockerfile); any other run has no version.
    private string ReadVersion()
    {
        var version = _configuration["Application:Version"];
        return string.IsNullOrEmpty(version) ? "lokalna" : version;
    }
}
