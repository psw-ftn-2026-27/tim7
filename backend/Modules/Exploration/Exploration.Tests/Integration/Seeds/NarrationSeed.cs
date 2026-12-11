using Exploration.Domain.Narrations;

namespace Exploration.Tests.Integration.Seeds;

internal static class NarrationSeed
{
    public static readonly TourNarration HarbourWalkNarrationWithoutRecordings;
    public static readonly TourNarration CanalWalkNarrationWithoutRecordings;
    public static readonly TourNarration QuayWalkNarrationWithAnOutdatedSecondRecording;
    public static readonly TourNarration PromenadeWalkNarrationWithCurrentRecordings;

    static NarrationSeed()
    {
        HarbourWalkNarrationWithoutRecordings = TourNarration.Enable(TourSeed.DraftHarbourWalkWithNarration.Id, new VoiceSettings("en-US-JennyNeural", NarrationSpeed.Normal));

        CanalWalkNarrationWithoutRecordings = TourNarration.Enable(TourSeed.DraftCanalWalkWithNarrationWhoseSecondKeyPointTheServiceRefuses.Id, new VoiceSettings("en-US-GuyNeural", NarrationSpeed.Slow));

        var quayKeyPoints = TourSeed.PublishableQuayWalkWithNarration.KeyPoints;
        QuayWalkNarrationWithAnOutdatedSecondRecording = TourNarration.Enable(TourSeed.PublishableQuayWalkWithNarration.Id, new VoiceSettings("en-US-JennyNeural", NarrationSpeed.Normal));
        QuayWalkNarrationWithAnOutdatedSecondRecording.Record(quayKeyPoints[0].Id, quayKeyPoints[0].Description, new VoiceSettings("en-US-JennyNeural", NarrationSpeed.Normal), "seed-railway-bridge.mp3", new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc));
        QuayWalkNarrationWithAnOutdatedSecondRecording.Record(quayKeyPoints[1].Id, "An older description of the city beach.", new VoiceSettings("en-US-JennyNeural", NarrationSpeed.Normal), "seed-city-beach.mp3", new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc));

        var promenadeKeyPoints = TourSeed.PublishedFreePromenadeWalkWithNarration.KeyPoints;
        PromenadeWalkNarrationWithCurrentRecordings = TourNarration.Enable(TourSeed.PublishedFreePromenadeWalkWithNarration.Id, new VoiceSettings("en-US-GuyNeural", NarrationSpeed.Normal));
        PromenadeWalkNarrationWithCurrentRecordings.Record(promenadeKeyPoints[0].Id, promenadeKeyPoints[0].Description, new VoiceSettings("en-US-GuyNeural", NarrationSpeed.Normal), "seed-ferry-landing.mp3", new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc));
        PromenadeWalkNarrationWithCurrentRecordings.Record(promenadeKeyPoints[1].Id, promenadeKeyPoints[1].Description, new VoiceSettings("en-US-GuyNeural", NarrationSpeed.Normal), "seed-fishermens-huts.mp3", new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc));
    }

    public static TourNarration[] All => [HarbourWalkNarrationWithoutRecordings, CanalWalkNarrationWithoutRecordings, QuayWalkNarrationWithAnOutdatedSecondRecording, PromenadeWalkNarrationWithCurrentRecordings];
}
