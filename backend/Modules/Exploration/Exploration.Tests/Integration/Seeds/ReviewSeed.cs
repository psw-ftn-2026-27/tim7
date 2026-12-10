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

    // The monasteries' reviews are written one after another, so each is newer than the one before it.
    public static readonly Review FirstDemoExplorersFiveStarReviewOfTheMonasteries = new(
        DemoUsers.Explorer1,
        TourSeed.PublishedMonasteries.Id,
        new Rating(5),
        "Krušedol i Grgeteg su prelepi, a vodič zna mnogo o istoriji Fruške gore.",
        ["/images/exploration/seed-recenzija-krusedol.jpg"],
        100);

    public static readonly Review SecondDemoExplorersFourStarReviewOfTheMonasteries = new(
        DemoUsers.Explorer2,
        TourSeed.PublishedMonasteries.Id,
        new Rating(4),
        "Lepa tura, samo je vožnja između manastira duga.",
        [],
        100);

    public static readonly Review ThirdDemoExplorersTwoStarReviewOfTheMonasteries = new(
        DemoUsers.Explorer3,
        TourSeed.PublishedMonasteries.Id,
        new Rating(2),
        "Previše vremena u autu, a premalo u samim manastirima.",
        [],
        100);

    public static Review[] All =>
    [
        SeventhExplorersReviewOfTheFreeOldTownWalkWithImages,
        FirstDemoExplorersFiveStarReviewOfTheMonasteries,
        SecondDemoExplorersFourStarReviewOfTheMonasteries,
        ThirdDemoExplorersTwoStarReviewOfTheMonasteries
    ];
}
