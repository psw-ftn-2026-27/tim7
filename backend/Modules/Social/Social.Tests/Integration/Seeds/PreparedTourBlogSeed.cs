using Shared.Tests;
using Social.Domain.Blogs;
using Social.Domain.PreparedTourBlogs;

namespace Social.Tests.Integration.Seeds;

// Tours, tour executions and key points are referenced by IDs unknown to Exploration, because the owner
// of a stored prepared blog is known without it.
internal static class PreparedTourBlogSeed
{
    public static readonly PreparedTourBlog ExplorersWaitingFortressWalkWithOneImageAndOneSentence;

    static PreparedTourBlogSeed()
    {
        var plateau = new TourBlogSection(Guid.NewGuid(), 1, "Gornji plato", new KeyPointLocation(45.2524, 19.8622), true);
        var clockTower = new TourBlogSection(Guid.NewGuid(), 2, "Sahat kula", new KeyPointLocation(45.2532, 19.8614), false);
        var galleries = new TourBlogSection(Guid.NewGuid(), 3, "Podzemne galerije", new KeyPointLocation(45.2540, 19.8606), true);
        ExplorersWaitingFortressWalkWithOneImageAndOneSentence = new(WellKnownUsers.Explorer, Guid.NewGuid(), Guid.NewGuid(), "Šetnja tvrđavom", [plateau, clockTower, galleries]);
        ExplorersWaitingFortressWalkWithOneImageAndOneSentence.AddImages(["https://example.com/plato.jpg", "https://example.com/nerasporedjena.jpg"]);
        ExplorersWaitingFortressWalkWithOneImageAndOneSentence.PlaceImage("https://example.com/plato.jpg", plateau.KeyPointId, 0);
        ExplorersWaitingFortressWalkWithOneImageAndOneSentence.WriteSentence(clockTower.KeyPointId, "Kazaljke sata su obrnute.");
    }

    public static PreparedTourBlog[] All => [ExplorersWaitingFortressWalkWithOneImageAndOneSentence];
}
