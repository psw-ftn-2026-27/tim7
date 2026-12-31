using Exploration.Application;
using Exploration.Application.KeyPointAuthoring;
using Exploration.Application.LocationSearches;
using Exploration.Application.NarrationAuthoring;
using Exploration.Application.Narrations;
using Exploration.Application.PostcardAnalytics;
using Exploration.Application.Postcards;
using Exploration.Application.PostcardSending;
using Exploration.Application.Reviews;
using Exploration.Application.TourAuthoring;
using Exploration.Application.TourBrowsing;
using Exploration.Application.TourExecutions;
using Exploration.Application.TourExecutionBrowsing;
using Exploration.Application.TourExecutionTracking;
using Exploration.Application.TourPreferences;
using Exploration.Application.TourPreferenceSetup;
using Exploration.Application.TourReviewing;
using Exploration.Application.Tours;
using Exploration.Contracts;
using Exploration.Domain.Narrations;
using Exploration.Domain.Postcards;
using Exploration.Domain.Reviews;
using Exploration.Domain.TourExecutions;
using Exploration.Infrastructure.Images;
using Exploration.Infrastructure.Persistence;
using Exploration.Infrastructure.Persistence.LocationSearches;
using Exploration.Infrastructure.Persistence.Narrations;
using Exploration.Infrastructure.Persistence.Postcards;
using Exploration.Infrastructure.Persistence.Reviews;
using Exploration.Infrastructure.Persistence.TourExecutions;
using Exploration.Infrastructure.Persistence.TourPreferences;
using Exploration.Infrastructure.Persistence.Tours;
using Exploration.Infrastructure.Speech;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shared.Infrastructure;
using Shared.Infrastructure.Images;
using Exploration.Application.Chats;
using Exploration.Application.TourChat;
using Exploration.Infrastructure.Persistence.Chats;

namespace Exploration.Infrastructure;

public static class ExplorationModuleExtensions
{
    public static IServiceCollection AddExplorationModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleDbContext<ExplorationDbContext>(configuration, "exploration");
        services.AddHostedService<ExplorationModuleInitializer>();
        services.AddAutoMapper(mapper => mapper.AddProfile<ExplorationMapperProfile>());

        services.AddScoped<ITourRepository, TourRepository>();
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<ExplorationDbContext>());
        services.AddScoped<ITourReadRepository, TourReadRepository>();
        services.AddScoped<ITourPreferenceRepository, TourPreferenceRepository>();
        services.AddScoped<ITourPreferenceReadRepository, TourPreferenceReadRepository>();
        services.AddScoped<ILocationSearchRepository, LocationSearchRepository>();
        services.AddScoped<ITourExecutionRepository, TourExecutionRepository>();
        services.AddScoped<ITourExecutionReadRepository, TourExecutionReadRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<IReviewReadRepository, ReviewReadRepository>();
        services.AddScoped<IPostcardRepository, PostcardRepository>();
        services.AddScoped<IPostcardReadRepository, PostcardReadRepository>();
        services.AddScoped<IChatRepository, ChatRepository>();
        services.AddScoped<IChatReadRepository, ChatReadRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();
        services.AddScoped<IMessageReadRepository, MessageReadRepository>();
        services.AddScoped<IImageStore, ExplorationImageStore>();
        services.AddScoped<IImageUsage, ExplorationImageUsage>();
        services.AddScoped<ITourNarrationRepository, TourNarrationRepository>();
        services.AddScoped<IAudioStore, ExplorationAudioStore>();
        services.AddHttpClient<AzureTextToSpeech>();
        // In Development without a key the fake answers, so development, tests and CI never call the service.
        // Everywhere else the real client is chosen, and without a key it refuses to send anything.
        services.AddScoped<ITextToSpeech>(provider =>
        {
            var environment = provider.GetRequiredService<IHostEnvironment>();
            var key = provider.GetRequiredService<IConfiguration>()["AzureSpeech:Key"];
            if (environment.IsDevelopment() && string.IsNullOrWhiteSpace(key))
            {
                return new FakeTextToSpeech();
            }
            return provider.GetRequiredService<AzureTextToSpeech>();
        });

        services.AddScoped<TourAuthoringService>();
        services.AddScoped<TourAuthoringQueries>();
        services.AddScoped<KeyPointAuthoringService>();
        services.AddScoped<KeyPointAuthoringQueries>();
        services.AddScoped<TourBrowsingService>();
        services.AddScoped<TourBrowsingQueries>();
        services.AddScoped<TourChatService>();
        services.AddScoped<TourChatQueries>();
        services.AddScoped<TourPreferenceSetupService>();
        services.AddScoped<TourPreferenceSetupQueries>();
        services.AddScoped<TourExecutionStarter>();
        services.AddScoped<TourProgress>();
        services.AddScoped<TourExecutionStatisticsCalculator>();
        services.AddScoped<TourExecutionTrackingService>();
        services.AddScoped<NarrationListening>();
        services.AddScoped<TourExecutionTrackingQueries>();
        services.AddScoped<TourExecutionBrowsingQueries>();
        services.AddScoped<TourReviewer>();
        services.AddScoped<TourReviewingService>();
        services.AddScoped<TourReviewingQueries>();
        services.AddScoped<PostcardMaker>();
        services.AddScoped<PostcardSendingService>();
        services.AddScoped<PostcardSendingQueries>();
        services.AddScoped<PostcardStatisticsCalculator>();
        services.AddScoped<PostcardAnalyticsQueries>();
        services.AddScoped<TourNarrator>();
        services.AddScoped<NarrationAuthoringService>();
        services.AddScoped<NarrationAuthoringQueries>();
        services.AddScoped<IExplorationApi, ExplorationApi>();

        return services;
    }
}
