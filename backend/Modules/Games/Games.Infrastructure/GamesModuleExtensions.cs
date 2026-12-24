using Games.Application;
using Games.Application.GoalManagement;
using Games.Application.Goals;
using Games.Application.QuizLifecycle;
using Games.Application.QuizManagement;
using Games.Application.QuizSolving;
using Games.Application.Quizzes;
using Games.Application.LocationChallengeAuthoring;
using Games.Application.LocationChallengePlaying;
using Games.Application.LocationChallenges;
using Games.Application.SocialChallengeAuthoring;
using Games.Application.SocialChallengeLifecycle;
using Games.Application.SocialChallengeSolving;
using Games.Application.SocialChallenges;
using Games.Application.XpAccounts;
using Games.Application.XpProgress;
using Games.Infrastructure.Images;
using Games.Infrastructure.Jobs;
using Games.Infrastructure.Persistence;
using Games.Infrastructure.Persistence.Goals;
using Games.Infrastructure.Persistence.Quizzes;
using Games.Infrastructure.Persistence.LocationChallenges;
using Games.Infrastructure.Persistence.SocialChallenges;
using Games.Infrastructure.Persistence.Xp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infrastructure;
using Shared.Infrastructure.Images;
using Shared.Infrastructure.Jobs;

namespace Games.Infrastructure;

public static class GamesModuleExtensions
{
    public static IServiceCollection AddGamesModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleDbContext<GamesDbContext>(configuration, "games");
        services.AddHostedService<GamesModuleInitializer>();
        services.AddAutoMapper(mapper => mapper.AddProfile<GamesMapperProfile>());

        services.AddScoped<ISocialChallengeRepository, SocialChallengeRepository>();
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<GamesDbContext>());
        services.AddScoped<IQuizRepository, QuizRepository>();
        services.AddScoped<IQuizReadRepository, QuizReadRepository>();

        services.AddScoped<QuizManagementService>();
        services.AddScoped<QuizManagementQueries>();
        services.AddScoped<QuizLifecycleService>();

        services.AddScoped<IQuizAttemptRepository, QuizAttemptRepository>();
        services.AddScoped<IQuizAttemptReadRepository, QuizAttemptReadRepository>();
        services.AddScoped<QuizSolvingService>();
        services.AddScoped<QuizSolvingQueries>();

        services.AddScoped<ISocialChallengeReadRepository, SocialChallengeReadRepository>();

        services.AddScoped<ILocationChallengeRepository, LocationChallengeRepository>();
        services.AddScoped<ILocationChallengeReadRepository, LocationChallengeReadRepository>();
        services.AddScoped<ILocationChallengeProgressRepository, LocationChallengeProgressRepository>();
        services.AddScoped<ILocationChallengeProgressReadRepository, LocationChallengeProgressReadRepository>();
        services.AddScoped<IImageStore, GamesImageStore>();
        services.AddScoped<IImageUsage, GamesImageUsage>();

        services.AddScoped<SocialChallengeAuthoringService>();
        services.AddScoped<SocialChallengeAuthoringQueries>();
        services.AddScoped<SocialChallengeLifecycleService>();

        services.AddScoped<ISocialChallengeRunRepository, SocialChallengeRunRepository>();
        services.AddScoped<ISocialChallengeRunReadRepository, SocialChallengeRunReadRepository>();
        services.AddScoped<SocialChallengeSolvingService>();
        services.AddScoped<SocialChallengeSolvingQueries>();

        services.AddScoped<LocationChallengeAuthoringService>();
        services.AddScoped<LocationChallengeAuthoringQueries>();
        services.AddScoped<LocationChallengePlayingService>();
        services.AddScoped<LocationChallengePlayingQueries>();

        services.AddScoped<IXpAccountRepository, XpAccountRepository>();
        services.AddScoped<IXpAccountReadRepository, XpAccountReadRepository>();
        services.AddScoped<XpProgressQueries>();

        services.AddScoped<IGoalRepository, GoalRepository>();
        services.AddScoped<IGoalReadRepository, GoalReadRepository>();
        services.AddScoped<IGoalExpiryScheduler, GoalExpiryScheduler>();
        services.AddScoped<IJobHandler, GoalExpiryJobHandler>();
        services.AddScoped<GoalManagementService>();
        services.AddScoped<GoalManagementQueries>();

        return services;
    }
}
