using Exploration.Domain.TourExecutions;
using Exploration.Domain.Tours;
using Shared.Tests;

namespace Exploration.Tests.Integration.Seeds;

internal static class TourExecutionSeed
{
    // Tourists local to these seeds: Explorer and SecondExplorer are already bound to other tests.
    public static readonly Guid ThirdExplorer = Guid.Parse("00000000-0000-0000-0000-000000000004");
    public static readonly Guid FourthExplorer = Guid.Parse("00000000-0000-0000-0000-000000000005");
    public static readonly Guid FifthExplorer = Guid.Parse("00000000-0000-0000-0000-000000000006");
    public static readonly Guid SixthExplorer = Guid.Parse("00000000-0000-0000-0000-000000000007");
    public static readonly Guid SeventhExplorer = Guid.Parse("00000000-0000-0000-0000-000000000008");
    public static readonly Guid EighthExplorer = Guid.Parse("00000000-0000-0000-0000-000000000009");
    public static readonly Guid NinthExplorer = Guid.Parse("00000000-0000-0000-0000-000000000010");
    public static readonly Guid TenthExplorer = Guid.Parse("00000000-0000-0000-0000-000000000011");
    public static readonly Guid EleventhExplorer = Guid.Parse("00000000-0000-0000-0000-000000000012");
    public static readonly Guid TwelfthExplorer = Guid.Parse("00000000-0000-0000-0000-000000000013");

    // A session keeps only the postcard's ID. A fixed one, because PostcardSeed already takes its tourists from this class.
    private static readonly Guid PostcardOfTheVineyardsId = Guid.Parse("00000000-0000-0000-0010-000000000001");

    public static readonly TourExecution ExplorersActiveExecution = new(WellKnownUsers.Explorer, TourSeed.PublishedFreeTourWithHiddenFirstKeyPoint.Id, new Location(45.2690, 19.8790));
    public static readonly TourExecution SecondExplorersAbandonedExecution;
    public static readonly TourExecution ThirdExplorersActiveExecutionOfArchivedTour = new(ThirdExplorer, TourSeed.ArchivedLakeside.Id, new Location(46.0980, 19.7690));
    public static readonly TourExecution FourthExplorersActiveExecutionPastTheFirstKeyPoint;
    public static readonly TourExecution FifthExplorersAbandonedExecutionPastTheFirstKeyPoint;
    public static readonly TourExecution FifthExplorersCompletedExecution;
    public static readonly TourExecution SixthExplorersAbandonedExecutionPastTheFirstKeyPointOfTheFreeOldTownWalk;
    public static readonly TourExecution SeventhExplorersCompletedExecutionOfTheFreeOldTownWalk;
    public static readonly TourExecution EighthExplorersActiveExecutionPastTheFirstKeyPointOfTheNarratedPromenadeWalk;
    public static readonly TourExecution NinthExplorersAbandonedExecutionPastTheHiddenFirstKeyPointOfTheWetlandWalk;
    public static readonly TourExecution NinthExplorersCompletedExecutionOfTheFreeOldTownWalk;
    public static readonly TourExecution NinthExplorersActiveExecutionOfTheFreeOldTownWalk;
    public static readonly TourExecution TenthExplorersEarlierAbandonedExecutionOfTheVineyards;
    public static readonly TourExecution TenthExplorersCompletedExecutionOfTheFreeOldTownWalk;
    public static readonly TourExecution TenthExplorersLatestAbandonedExecutionOfTheVineyards;
    public static readonly TourExecution EleventhExplorersCompletedExecutionOfTheBikeRide;
    public static readonly TourExecution EleventhExplorersCompletedExecutionOfTheVineyards;
    public static readonly TourExecution EleventhExplorersCompletedExecutionOfTheLakeside;
    public static readonly TourExecution EleventhExplorersCompletedExecutionOfThePromenadeWalk;
    public static readonly TourExecution EleventhExplorersFirstCompletedExecutionOfTheWetlandWalk;
    public static readonly TourExecution EleventhExplorersSecondCompletedExecutionOfTheWetlandWalk;
    public static readonly TourExecution EleventhExplorersAbandonedExecutionOfTheFreeOldTownWalk;
    public static readonly TourExecution TwelfthExplorersAbandonedExecutionOfTheVineyardsStartedFromAPostcard;

    static TourExecutionSeed()
    {
        SecondExplorersAbandonedExecution = new(WellKnownUsers.SecondExplorer, TourSeed.PublishedOldTownWalk.Id, new Location(45.2549, 19.8449));
        SecondExplorersAbandonedExecution.Abandon();

        // Built before the fifth tourist's sessions, so its completion of the first key point is the earliest one of the tour.
        FourthExplorersActiveExecutionPastTheFirstKeyPoint = new(FourthExplorer, TourSeed.PublishedVineyards.Id, new Location(45.2030, 19.9345));
        FourthExplorersActiveExecutionPastTheFirstKeyPoint.RecordPosition(new Location(45.2024, 19.9338));
        FourthExplorersActiveExecutionPastTheFirstKeyPoint.CompleteKeyPoint(TourSeed.PublishedVineyards.KeyPoints[0].Id, 2);

        FifthExplorersAbandonedExecutionPastTheFirstKeyPoint = new(FifthExplorer, TourSeed.PublishedVineyards.Id, new Location(45.2030, 19.9345));
        FifthExplorersAbandonedExecutionPastTheFirstKeyPoint.RecordPosition(new Location(45.2025, 19.9339));
        FifthExplorersAbandonedExecutionPastTheFirstKeyPoint.CompleteKeyPoint(TourSeed.PublishedVineyards.KeyPoints[0].Id, 2);
        FifthExplorersAbandonedExecutionPastTheFirstKeyPoint.Abandon();

        FifthExplorersCompletedExecution = new(FifthExplorer, TourSeed.PublishedVineyards.Id, new Location(45.2030, 19.9345));
        FifthExplorersCompletedExecution.RecordPosition(new Location(45.2025, 19.9339));
        FifthExplorersCompletedExecution.CompleteKeyPoint(TourSeed.PublishedVineyards.KeyPoints[0].Id, 2);
        FifthExplorersCompletedExecution.RecordPosition(new Location(45.1960, 19.9200));
        FifthExplorersCompletedExecution.CompleteKeyPoint(TourSeed.PublishedVineyards.KeyPoints[1].Id, 2);

        SixthExplorersAbandonedExecutionPastTheFirstKeyPointOfTheFreeOldTownWalk = new(SixthExplorer, TourSeed.PublishedOldTownWalk.Id, new Location(45.2549, 19.8449));
        SixthExplorersAbandonedExecutionPastTheFirstKeyPointOfTheFreeOldTownWalk.RecordPosition(new Location(45.2551, 19.8451));
        SixthExplorersAbandonedExecutionPastTheFirstKeyPointOfTheFreeOldTownWalk.CompleteKeyPoint(TourSeed.PublishedOldTownWalk.KeyPoints[0].Id, 2);
        SixthExplorersAbandonedExecutionPastTheFirstKeyPointOfTheFreeOldTownWalk.Abandon();

        SeventhExplorersCompletedExecutionOfTheFreeOldTownWalk = new(SeventhExplorer, TourSeed.PublishedOldTownWalk.Id, new Location(45.2549, 19.8449));
        SeventhExplorersCompletedExecutionOfTheFreeOldTownWalk.RecordPosition(new Location(45.2551, 19.8451));
        SeventhExplorersCompletedExecutionOfTheFreeOldTownWalk.CompleteKeyPoint(TourSeed.PublishedOldTownWalk.KeyPoints[0].Id, 2);
        SeventhExplorersCompletedExecutionOfTheFreeOldTownWalk.RecordPosition(new Location(45.2547, 19.8508));
        SeventhExplorersCompletedExecutionOfTheFreeOldTownWalk.CompleteKeyPoint(TourSeed.PublishedOldTownWalk.KeyPoints[1].Id, 2);

        EighthExplorersActiveExecutionPastTheFirstKeyPointOfTheNarratedPromenadeWalk = new(EighthExplorer, TourSeed.PublishedFreePromenadeWalkWithNarration.Id, new Location(45.2460, 19.8560));
        EighthExplorersActiveExecutionPastTheFirstKeyPointOfTheNarratedPromenadeWalk.RecordPosition(new Location(45.2461, 19.8561));
        EighthExplorersActiveExecutionPastTheFirstKeyPointOfTheNarratedPromenadeWalk.CompleteKeyPoint(TourSeed.PublishedFreePromenadeWalkWithNarration.KeyPoints[0].Id, 2);

        NinthExplorersAbandonedExecutionPastTheHiddenFirstKeyPointOfTheWetlandWalk = new(NinthExplorer, TourSeed.ArchivedWetlandWalkWithHiddenFirstAndLastKeyPoint.Id, new Location(45.2990, 19.8990));
        NinthExplorersAbandonedExecutionPastTheHiddenFirstKeyPointOfTheWetlandWalk.RecordPosition(new Location(45.3000, 19.9000));
        NinthExplorersAbandonedExecutionPastTheHiddenFirstKeyPointOfTheWetlandWalk.CompleteKeyPoint(TourSeed.ArchivedWetlandWalkWithHiddenFirstAndLastKeyPoint.KeyPoints[0].Id, 3);
        NinthExplorersAbandonedExecutionPastTheHiddenFirstKeyPointOfTheWetlandWalk.RecordPosition(new Location(45.3010, 19.9010));
        NinthExplorersAbandonedExecutionPastTheHiddenFirstKeyPointOfTheWetlandWalk.Abandon();

        NinthExplorersCompletedExecutionOfTheFreeOldTownWalk = new(NinthExplorer, TourSeed.PublishedOldTownWalk.Id, new Location(45.2549, 19.8449));
        NinthExplorersCompletedExecutionOfTheFreeOldTownWalk.CompleteKeyPoint(TourSeed.PublishedOldTownWalk.KeyPoints[0].Id, 2);
        NinthExplorersCompletedExecutionOfTheFreeOldTownWalk.CompleteKeyPoint(TourSeed.PublishedOldTownWalk.KeyPoints[1].Id, 2);

        NinthExplorersActiveExecutionOfTheFreeOldTownWalk = new(NinthExplorer, TourSeed.PublishedOldTownWalk.Id, new Location(45.2549, 19.8449));
        NinthExplorersActiveExecutionOfTheFreeOldTownWalk.RecordPosition(new Location(45.2560, 19.8460));

        TenthExplorersEarlierAbandonedExecutionOfTheVineyards = new(TenthExplorer, TourSeed.PublishedVineyards.Id, new Location(45.2030, 19.9345));
        TenthExplorersEarlierAbandonedExecutionOfTheVineyards.Abandon();

        TenthExplorersCompletedExecutionOfTheFreeOldTownWalk = new(TenthExplorer, TourSeed.PublishedOldTownWalk.Id, new Location(45.2549, 19.8449));
        TenthExplorersCompletedExecutionOfTheFreeOldTownWalk.CompleteKeyPoint(TourSeed.PublishedOldTownWalk.KeyPoints[0].Id, 2);
        TenthExplorersCompletedExecutionOfTheFreeOldTownWalk.CompleteKeyPoint(TourSeed.PublishedOldTownWalk.KeyPoints[1].Id, 2);

        TenthExplorersLatestAbandonedExecutionOfTheVineyards = new(TenthExplorer, TourSeed.PublishedVineyards.Id, new Location(45.2030, 19.9345));
        TenthExplorersLatestAbandonedExecutionOfTheVineyards.Abandon();

        EleventhExplorersCompletedExecutionOfTheBikeRide = new(EleventhExplorer, TourSeed.PublishedBikeRideToPetrovaradin.Id, new Location(45.2500, 19.8500));
        EleventhExplorersCompletedExecutionOfTheBikeRide.CompleteKeyPoint(TourSeed.PublishedBikeRideToPetrovaradin.KeyPoints[0].Id, 2);
        EleventhExplorersCompletedExecutionOfTheBikeRide.CompleteKeyPoint(TourSeed.PublishedBikeRideToPetrovaradin.KeyPoints[1].Id, 2);

        EleventhExplorersCompletedExecutionOfTheVineyards = new(EleventhExplorer, TourSeed.PublishedVineyards.Id, new Location(45.2500, 19.8500));
        EleventhExplorersCompletedExecutionOfTheVineyards.CompleteKeyPoint(TourSeed.PublishedVineyards.KeyPoints[0].Id, 2);
        EleventhExplorersCompletedExecutionOfTheVineyards.CompleteKeyPoint(TourSeed.PublishedVineyards.KeyPoints[1].Id, 2);

        EleventhExplorersCompletedExecutionOfTheLakeside = new(EleventhExplorer, TourSeed.ArchivedLakeside.Id, new Location(45.2500, 19.8500));
        EleventhExplorersCompletedExecutionOfTheLakeside.CompleteKeyPoint(TourSeed.ArchivedLakeside.KeyPoints[0].Id, 2);
        EleventhExplorersCompletedExecutionOfTheLakeside.CompleteKeyPoint(TourSeed.ArchivedLakeside.KeyPoints[1].Id, 2);

        EleventhExplorersCompletedExecutionOfThePromenadeWalk = new(EleventhExplorer, TourSeed.PublishedFreePromenadeWalkWithNarration.Id, new Location(45.2500, 19.8500));
        EleventhExplorersCompletedExecutionOfThePromenadeWalk.CompleteKeyPoint(TourSeed.PublishedFreePromenadeWalkWithNarration.KeyPoints[0].Id, 2);
        EleventhExplorersCompletedExecutionOfThePromenadeWalk.CompleteKeyPoint(TourSeed.PublishedFreePromenadeWalkWithNarration.KeyPoints[1].Id, 2);

        EleventhExplorersFirstCompletedExecutionOfTheWetlandWalk = new(EleventhExplorer, TourSeed.ArchivedWetlandWalkWithHiddenFirstAndLastKeyPoint.Id, new Location(45.2500, 19.8500));
        EleventhExplorersFirstCompletedExecutionOfTheWetlandWalk.CompleteKeyPoint(TourSeed.ArchivedWetlandWalkWithHiddenFirstAndLastKeyPoint.KeyPoints[0].Id, 3);
        EleventhExplorersFirstCompletedExecutionOfTheWetlandWalk.CompleteKeyPoint(TourSeed.ArchivedWetlandWalkWithHiddenFirstAndLastKeyPoint.KeyPoints[1].Id, 3);
        EleventhExplorersFirstCompletedExecutionOfTheWetlandWalk.CompleteKeyPoint(TourSeed.ArchivedWetlandWalkWithHiddenFirstAndLastKeyPoint.KeyPoints[2].Id, 3);

        EleventhExplorersSecondCompletedExecutionOfTheWetlandWalk = new(EleventhExplorer, TourSeed.ArchivedWetlandWalkWithHiddenFirstAndLastKeyPoint.Id, new Location(45.2500, 19.8500));
        EleventhExplorersSecondCompletedExecutionOfTheWetlandWalk.CompleteKeyPoint(TourSeed.ArchivedWetlandWalkWithHiddenFirstAndLastKeyPoint.KeyPoints[0].Id, 3);
        EleventhExplorersSecondCompletedExecutionOfTheWetlandWalk.CompleteKeyPoint(TourSeed.ArchivedWetlandWalkWithHiddenFirstAndLastKeyPoint.KeyPoints[1].Id, 3);
        EleventhExplorersSecondCompletedExecutionOfTheWetlandWalk.CompleteKeyPoint(TourSeed.ArchivedWetlandWalkWithHiddenFirstAndLastKeyPoint.KeyPoints[2].Id, 3);

        EleventhExplorersAbandonedExecutionOfTheFreeOldTownWalk = new(EleventhExplorer, TourSeed.PublishedOldTownWalk.Id, new Location(45.2500, 19.8500));
        EleventhExplorersAbandonedExecutionOfTheFreeOldTownWalk.Abandon();

        TwelfthExplorersAbandonedExecutionOfTheVineyardsStartedFromAPostcard = new(TwelfthExplorer, TourSeed.PublishedVineyards.Id, new Location(45.2030, 19.9345), PostcardOfTheVineyardsId);
        TwelfthExplorersAbandonedExecutionOfTheVineyardsStartedFromAPostcard.Abandon();
    }

    public static TourExecution[] All =>
    [
        ExplorersActiveExecution,
        SecondExplorersAbandonedExecution,
        ThirdExplorersActiveExecutionOfArchivedTour,
        FourthExplorersActiveExecutionPastTheFirstKeyPoint,
        FifthExplorersAbandonedExecutionPastTheFirstKeyPoint,
        FifthExplorersCompletedExecution,
        SixthExplorersAbandonedExecutionPastTheFirstKeyPointOfTheFreeOldTownWalk,
        SeventhExplorersCompletedExecutionOfTheFreeOldTownWalk,
        EighthExplorersActiveExecutionPastTheFirstKeyPointOfTheNarratedPromenadeWalk,
        NinthExplorersAbandonedExecutionPastTheHiddenFirstKeyPointOfTheWetlandWalk,
        NinthExplorersCompletedExecutionOfTheFreeOldTownWalk,
        NinthExplorersActiveExecutionOfTheFreeOldTownWalk,
        TenthExplorersEarlierAbandonedExecutionOfTheVineyards,
        TenthExplorersCompletedExecutionOfTheFreeOldTownWalk,
        TenthExplorersLatestAbandonedExecutionOfTheVineyards,
        EleventhExplorersCompletedExecutionOfTheBikeRide,
        EleventhExplorersCompletedExecutionOfTheVineyards,
        EleventhExplorersCompletedExecutionOfTheLakeside,
        EleventhExplorersCompletedExecutionOfThePromenadeWalk,
        EleventhExplorersFirstCompletedExecutionOfTheWetlandWalk,
        EleventhExplorersSecondCompletedExecutionOfTheWetlandWalk,
        EleventhExplorersAbandonedExecutionOfTheFreeOldTownWalk,
        TwelfthExplorersAbandonedExecutionOfTheVineyardsStartedFromAPostcard
    ];
}
