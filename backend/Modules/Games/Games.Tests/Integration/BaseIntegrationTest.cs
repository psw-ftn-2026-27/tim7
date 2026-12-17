using System.Text.Json;
using System.Text.Json.Serialization;
using Games.Application.GoalManagement;
using Games.Infrastructure.Jobs;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration;

public sealed class GamesApiFactory : ExplorerApiFactory;

[CollectionDefinition("Integration")]
public sealed class IntegrationCollection : ICollectionFixture<GamesApiFactory>;

[Collection("Integration")]
public abstract class BaseIntegrationTest
{
    protected static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    protected readonly GamesApiFactory Factory;

    protected BaseIntegrationTest(GamesApiFactory factory)
    {
        Factory = factory;
        Factory.Reseed<GamesDbContext>(GamesSeed.All);
    }

    protected async Task ScheduleExpiryAsync(Guid goalId, DateTime deadline)
    {
        using var scope = Factory.Services.CreateScope();
        var scheduler = scope.ServiceProvider.GetRequiredService<IGoalExpiryScheduler>();
        await scheduler.ScheduleExpiryAsync(goalId, deadline);
    }

    // The jobs schema belongs to the platform, so the scheduled expiry is read from its table.
    protected List<DateTime> WaitingExpiries(Guid goalId)
    {
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        return assertContext.Database
            .SqlQuery<DateTime>($"""
                SELECT "RunAt" AS "Value" FROM jobs."ScheduledJobs"
                WHERE "Key_Kind" = {GoalExpiryScheduler.Kind} AND "Key_SubjectId" = {goalId.ToString()} AND "Status" = 'Waiting'
                """)
            .ToList();
    }
}
