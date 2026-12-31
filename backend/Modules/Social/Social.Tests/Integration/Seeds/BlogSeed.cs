using Shared.Tests;
using Social.Domain.Blogs;
using Social.Domain.PreparedTourBlogs;

namespace Social.Tests.Integration.Seeds;

internal static class BlogSeed
{
    public static readonly Blog FortressImpressions = new(WellKnownUsers.Explorer, "Utisci sa tvrđave", "Obilazak Petrovaradinske tvrđave ostavio je snažan utisak: podzemne galerije, Sahat kula i pogled na Dunav.", ["https://example.com/tvrdjava.jpg"], null, []);
    public static readonly Blog CityNotes = new(WellKnownUsers.Explorer, "Beleške iz grada", "Kratke beleške sa šetnje centrom grada.", [], null, []);
    public static readonly Blog SecondExplorersDiary = new(WellKnownUsers.SecondExplorer, "Tuđi dnevnik", "Beleške drugog autora, vidljive samo njemu.", [], null, []);
    public static readonly Blog PublishedRiverbank;
    public static readonly Blog CommentedMuseumVisit;
    public static readonly Blog ArchivedDanubeCruise;
    public static readonly Blog VotedLakeTrip;
    public static readonly Blog CommentedByDemoUsers;
    public static readonly Blog SecondExplorersPublishedSomborWalk;
    public static readonly Blog DemoExplorer1sPublishedNoviSadWalk;
    public static readonly Blog DemoAdministrator1sPublishedNoviSadMarket;
    public static readonly Blog DemoExplorer3sUpvotedPublishedNoviSadVisit;
    public static readonly Blog DemoExplorer1sPublishedNoviSadFoodAndCultureWalk;
    public static readonly Blog DemoExplorer1sPublishedNoviSadNightlifeTour;
    public static readonly Blog DemoAdministrator1sPublishedNoviSadFoodMarket;
    public static readonly Blog DemoExplorer3sPublishedNoviSadFoodVisit;
    public static readonly Blog ExplorersPublishedFortressTourWithNonPublicClockTower;

    static BlogSeed()
    {
        PublishedRiverbank = new(WellKnownUsers.Explorer, "Zalasci na keju", "Fotografije i utisci sa večernje šetnje novosadskim kejom.", [], null, []);
        PublishedRiverbank.Publish();

        CommentedMuseumVisit = new(WellKnownUsers.Explorer, "Poseta muzeju", "Utisci sa stalne postavke Muzeja Vojvodine.", [], null, []);
        CommentedMuseumVisit.Publish();
        CommentedMuseumVisit.AddComment(WellKnownUsers.Administrator, "Odlična preporuka!");

        ArchivedDanubeCruise = new(WellKnownUsers.Explorer, "Krstarenje Dunavom", "Završen dnevnik jednodnevnog krstarenja od Novog Sada do Beočina.", [], null, []);
        ArchivedDanubeCruise.Publish();
        ArchivedDanubeCruise.Archive();

        VotedLakeTrip = new(WellKnownUsers.Explorer, "Izlet na jezero", "Utisci sa celodnevnog izleta na Palićko jezero.", [], null, []);
        VotedLakeTrip.Publish();
        VotedLakeTrip.Vote(WellKnownUsers.Administrator, BlogVoteType.Upvote);
        VotedLakeTrip.Vote(WellKnownUsers.SecondExplorer, BlogVoteType.Upvote);
        VotedLakeTrip.Vote(WellKnownUsers.Explorer, BlogVoteType.Downvote);

        CommentedByDemoUsers = new(WellKnownUsers.Explorer, "Šetnja Dunavskim parkom", "Utisci sa jutarnje šetnje Dunavskim parkom.", [], null, []);
        CommentedByDemoUsers.Publish();
        CommentedByDemoUsers.AddComment(DemoUsers.Explorer1, "Lepa preporuka.");
        CommentedByDemoUsers.AddComment(DemoUsers.Explorer2, "Prvi utisak.");
        CommentedByDemoUsers.UpdateComment(CommentedByDemoUsers.Comments[1].Id, DemoUsers.Explorer2, "Dopunjen utisak.", DateTime.UtcNow);

        SecondExplorersPublishedSomborWalk = new(WellKnownUsers.SecondExplorer, "Šetnja Somborom", "Utisci sa šetnje kroz zeleni Sombor.", [], new City("Sombor"), []);
        SecondExplorersPublishedSomborWalk.Publish();

        DemoExplorer1sPublishedNoviSadWalk = new(DemoUsers.Explorer1, "Šetnja Novim Sadom", "Utisci sa šetnje Zmaj Jovinom ulicom.", [], new City("Novi Sad"), []);
        DemoExplorer1sPublishedNoviSadWalk.Publish();

        DemoAdministrator1sPublishedNoviSadMarket = new(DemoUsers.Administrator1, "Futoška pijaca", "Utisci sa jutarnje Futoške pijace.", [], new City("novi sad "), []);
        DemoAdministrator1sPublishedNoviSadMarket.Publish();

        DemoExplorer3sUpvotedPublishedNoviSadVisit = new(DemoUsers.Explorer3, "Vikend u Novom Sadu", "Utisci sa vikend posete Novom Sadu.", [], new City("Novi Sad"), []);
        DemoExplorer3sUpvotedPublishedNoviSadVisit.Publish();
        DemoExplorer3sUpvotedPublishedNoviSadVisit.Vote(WellKnownUsers.Administrator, BlogVoteType.Upvote);

        DemoExplorer1sPublishedNoviSadFoodAndCultureWalk = new(DemoUsers.Explorer1, "Ukusi Starog grada", "Šetnja od pekare do muzeja u centru Novog Sada.", [], new City("Novi Sad"), [BlogCategory.Food, BlogCategory.Culture]);
        DemoExplorer1sPublishedNoviSadFoodAndCultureWalk.Publish();

        DemoExplorer1sPublishedNoviSadNightlifeTour = new(DemoUsers.Explorer1, "Noć u Laze Telečkog", "Utisci sa večernjeg izlaska u centru Novog Sada.", [], new City("Novi Sad"), [BlogCategory.Nightlife]);
        DemoExplorer1sPublishedNoviSadNightlifeTour.Publish();

        DemoAdministrator1sPublishedNoviSadFoodMarket = new(DemoUsers.Administrator1, "Doručak na Ribljoj pijaci", "Utisci sa doručka na Ribljoj pijaci.", [], new City("Novi Sad"), [BlogCategory.Food]);
        DemoAdministrator1sPublishedNoviSadFoodMarket.Publish();

        DemoExplorer3sPublishedNoviSadFoodVisit = new(DemoUsers.Explorer3, "Ručak uz Dunav", "Utisci sa ručka u restoranu na keju.", [], new City("Novi Sad"), [BlogCategory.Food]);
        DemoExplorer3sPublishedNoviSadFoodVisit.Publish();

        // A tour blog comes only from publishing a prepared one. The tour and its key points are unknown to Exploration,
        // because a published blog is read without it.
        var plateau = new TourBlogSection(Guid.NewGuid(), 1, "Gornji plato", new KeyPointLocation(45.2524, 19.8622), true);
        var clockTower = new TourBlogSection(Guid.NewGuid(), 2, "Sahat kula", new KeyPointLocation(45.2532, 19.8614), false);
        var galleries = new TourBlogSection(Guid.NewGuid(), 3, "Podzemne galerije", new KeyPointLocation(45.2540, 19.8606), true);
        var preparedFortressTour = new PreparedTourBlog(WellKnownUsers.Explorer, Guid.NewGuid(), Guid.NewGuid(), "Tura kroz tvrđavu", [plateau, clockTower, galleries]);
        preparedFortressTour.AddImages(["https://example.com/plato.jpg"]);
        preparedFortressTour.PlaceImage("https://example.com/plato.jpg", plateau.KeyPointId, 0);
        preparedFortressTour.WriteSentence(clockTower.KeyPointId, "Kazaljke sata su obrnute.");
        ExplorersPublishedFortressTourWithNonPublicClockTower = preparedFortressTour.Publish();
    }

    public static Blog[] All => [FortressImpressions, CityNotes, SecondExplorersDiary, PublishedRiverbank, CommentedMuseumVisit, ArchivedDanubeCruise, VotedLakeTrip, CommentedByDemoUsers, SecondExplorersPublishedSomborWalk, DemoExplorer1sPublishedNoviSadWalk, DemoAdministrator1sPublishedNoviSadMarket, DemoExplorer3sUpvotedPublishedNoviSadVisit, DemoExplorer1sPublishedNoviSadFoodAndCultureWalk, DemoExplorer1sPublishedNoviSadNightlifeTour, DemoAdministrator1sPublishedNoviSadFoodMarket, DemoExplorer3sPublishedNoviSadFoodVisit, ExplorersPublishedFortressTourWithNonPublicClockTower];
}
