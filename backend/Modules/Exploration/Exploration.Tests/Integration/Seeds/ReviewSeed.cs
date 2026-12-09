using Exploration.Domain.Reviews;

namespace Exploration.Tests.Integration.Seeds;

internal static class ReviewSeed
{
    public static readonly Review SeventhExplorersReviewOfTheFreeOldTownWalkWithImages = new(
        TourExecutionSeed.SeventhExplorer,
        TourSeed.PublishedOldTownWalk.Id,
        new Rating(4),
        "Lepa šetnja kroz staro jezgro, sa dosta zanimljivih priča.",
        ["/images/exploration/seed-recenzija-trg-slobode.jpg", "/images/exploration/seed-recenzija-dunavski-park.jpg"],
        TourExecutionSeed.SeventhExplorersCompletedExecutionOfTheFreeOldTownWalk.CompletionPercentage);

    public static Review[] All => [SeventhExplorersReviewOfTheFreeOldTownWalkWithImages];
}
