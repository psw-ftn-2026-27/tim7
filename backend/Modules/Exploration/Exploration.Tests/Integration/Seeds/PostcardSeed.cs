using Exploration.Domain.Postcards;
using Exploration.Domain.Tours;

namespace Exploration.Tests.Integration.Seeds;

internal static class PostcardSeed
{
    // Its excerpt is shorter than the story, and its key point has a secret.
    public static readonly Postcard FifthExplorersPostcardFromTheVineyardsWithAMessage = new(
        TourExecutionSeed.FifthExplorer,
        TourSeed.PublishedVineyards.Id,
        TourSeed.PublishedVineyards.KeyPoints[0].Id,
        TourSeed.PublishedVineyards.KeyPoints[0].Name,
        TourSeed.PublishedVineyards.KeyPoints[0].Location,
        TourSeed.PublishedVineyards.KeyPoints[0].Image,
        new Excerpt(TourSeed.PublishedVineyards.KeyPoints[0].Description, "u centru Sremskih Karlovaca"),
        "Pozdrav iz Karlovaca!");

    // Its data differs from the tour's current key point, as if the author had changed the key point after the postcard was made.
    public static readonly Postcard ThirdExplorersPostcardFromTheArchivedLakesideWithOlderData = new(
        TourExecutionSeed.ThirdExplorer,
        TourSeed.ArchivedLakeside.Id,
        TourSeed.ArchivedLakeside.KeyPoints[0].Id,
        "Stara terasa",
        new Location(46.1000, 19.7600),
        "/images/exploration/seed-stara-terasa.jpg",
        Excerpt.BeginningOf("Nekadašnja priča o terasi."),
        null);

    public static readonly Postcard FifthExplorersOpenedPostcardFromTheCellarInTheVineyards;

    // The tour is free, so any tourist can start it from this postcard.
    public static readonly Postcard SeventhExplorersPostcardFromTheFreeOldTownWalk = new(
        TourExecutionSeed.SeventhExplorer,
        TourSeed.PublishedOldTownWalk.Id,
        TourSeed.PublishedOldTownWalk.KeyPoints[1].Id,
        TourSeed.PublishedOldTownWalk.KeyPoints[1].Name,
        TourSeed.PublishedOldTownWalk.KeyPoints[1].Location,
        TourSeed.PublishedOldTownWalk.KeyPoints[1].Image,
        Excerpt.BeginningOf(TourSeed.PublishedOldTownWalk.KeyPoints[1].Description),
        null);

    static PostcardSeed()
    {
        FifthExplorersOpenedPostcardFromTheCellarInTheVineyards = new(
            TourExecutionSeed.FifthExplorer,
            TourSeed.PublishedVineyards.Id,
            TourSeed.PublishedVineyards.KeyPoints[1].Id,
            TourSeed.PublishedVineyards.KeyPoints[1].Name,
            TourSeed.PublishedVineyards.KeyPoints[1].Location,
            TourSeed.PublishedVineyards.KeyPoints[1].Image,
            Excerpt.BeginningOf(TourSeed.PublishedVineyards.KeyPoints[1].Description),
            null);
        FifthExplorersOpenedPostcardFromTheCellarInTheVineyards.Open(null, FifthExplorersOpenedPostcardFromTheCellarInTheVineyards.CreatedAt.AddHours(3));
    }

    public static Postcard[] All =>
    [
        FifthExplorersPostcardFromTheVineyardsWithAMessage,
        ThirdExplorersPostcardFromTheArchivedLakesideWithOlderData,
        FifthExplorersOpenedPostcardFromTheCellarInTheVineyards,
        SeventhExplorersPostcardFromTheFreeOldTownWalk
    ];
}
