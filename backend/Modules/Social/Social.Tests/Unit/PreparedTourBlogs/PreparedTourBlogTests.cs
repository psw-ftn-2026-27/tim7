using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Social.Domain.Blogs;
using Social.Domain.PreparedTourBlogs;
using Xunit;

namespace Social.Tests.Unit.PreparedTourBlogs;

public class PreparedTourBlogTests
{
    private const string PlateauImage = "/images/social/plato.jpg";
    private const string ClockTowerImage = "/images/social/kula.jpg";

    private static readonly Guid Plateau = Guid.NewGuid();
    private static readonly Guid ClockTower = Guid.NewGuid();
    private static readonly Guid Galleries = Guid.NewGuid();

    // The clock tower is the only key point that is not public in the tour's offer.
    private static PreparedTourBlog CreatePreparedBlog() =>
        new(WellKnownUsers.Explorer, Guid.NewGuid(), Guid.NewGuid(), "Šetnja tvrđavom",
        [
            new TourBlogSection(Plateau, 1, "Gornji plato", new KeyPointLocation(45.2524, 19.8622), true),
            new TourBlogSection(ClockTower, 2, "Sahat kula", new KeyPointLocation(45.2532, 19.8614), false),
            new TourBlogSection(Galleries, 3, "Podzemne galerije", new KeyPointLocation(45.2540, 19.8606), true)
        ]);

    private static PreparedTourBlog CreatePublishedPreparedBlog()
    {
        var preparedBlog = CreatePreparedBlog();
        preparedBlog.AddImages([ClockTowerImage]);
        preparedBlog.PlaceImage(ClockTowerImage, ClockTower, 0);
        preparedBlog.Publish();
        return preparedBlog;
    }

    public static TheoryData<Action<PreparedTourBlog>> Changes => new()
    {
        preparedBlog => preparedBlog.Rename("Novi naslov"),
        preparedBlog => preparedBlog.AddImages([PlateauImage]),
        preparedBlog => preparedBlog.PlaceImage(ClockTowerImage, Plateau, 0),
        preparedBlog => preparedBlog.UnplaceImage(ClockTowerImage),
        preparedBlog => preparedBlog.WriteSentence(Plateau, "Pogled na Dunav."),
        preparedBlog => preparedBlog.RemoveSection(Plateau),
        preparedBlog => preparedBlog.Publish()
    };

    [Fact]
    public void Tour_blog_without_a_placed_image_and_without_a_sentence_cannot_be_published()
    {
        var preparedBlog = CreatePreparedBlog();
        preparedBlog.AddImages([ClockTowerImage]);

        var publishing = () => preparedBlog.Publish();

        publishing.Should().Throw<DomainException>();
        preparedBlog.Status.Should().Be(PreparedTourBlogStatus.Waiting);
    }

    [Theory]
    [InlineData(new[] { ClockTowerImage }, null)]
    [InlineData(new string[0], "Kazaljke sata su obrnute.")]
    public void Tour_blog_with_only_one_image_or_one_sentence_is_published_and_the_other_key_points_keep_only_their_name(string[] images, string? sentence)
    {
        var preparedBlog = CreatePreparedBlog();
        preparedBlog.AddImages([.. images]);
        foreach (var image in images)
        {
            preparedBlog.PlaceImage(image, ClockTower, 0);
        }
        preparedBlog.WriteSentence(ClockTower, sentence);

        var blog = preparedBlog.Publish();

        blog.Status.Should().Be(BlogStatus.Published);
        blog.Sections.Select(section => section.KeyPointName).Should().Equal("Gornji plato", "Sahat kula", "Podzemne galerije");
        blog.Sections[1].Images.Should().Equal(images);
        blog.Sections[1].Sentence.Should().Be(sentence);
        blog.Sections.Where(section => section.KeyPointName != "Sahat kula")
            .Should().OnlyContain(section => section.Images.Count == 0 && section.Sentence == null);
    }

    [Fact]
    public void Image_cannot_be_placed_on_a_key_point_that_is_not_in_the_blog()
    {
        var preparedBlog = CreatePreparedBlog();
        preparedBlog.AddImages([PlateauImage]);

        var placing = () => preparedBlog.PlaceImage(PlateauImage, Guid.NewGuid(), 0);

        placing.Should().Throw<DomainException>();
        preparedBlog.UnassignedImages.Should().Equal(PlateauImage);
    }

    [Fact]
    public void Removed_key_point_disappears_with_its_images_and_sentence_and_the_others_stay_in_the_order_of_the_tour()
    {
        var preparedBlog = CreatePreparedBlog();
        preparedBlog.AddImages([PlateauImage, ClockTowerImage]);
        preparedBlog.PlaceImage(PlateauImage, Plateau, 0);
        preparedBlog.PlaceImage(ClockTowerImage, ClockTower, 0);
        preparedBlog.WriteSentence(ClockTower, "Kazaljke sata su obrnute.");

        preparedBlog.RemoveSection(ClockTower);

        preparedBlog.Sections.Select(section => section.KeyPointId).Should().Equal(Plateau, Galleries);
        preparedBlog.Sections.SelectMany(section => section.Images).Should().Equal(PlateauImage);
        preparedBlog.UnassignedImages.Should().BeEmpty();
    }

    [Theory]
    [MemberData(nameof(Changes))]
    public void Published_prepared_blog_cannot_be_changed_or_published_again(Action<PreparedTourBlog> change)
    {
        var preparedBlog = CreatePublishedPreparedBlog();

        var changing = () => change(preparedBlog);

        changing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Published_blog_has_no_place_of_a_key_point_that_is_not_public_in_the_tours_offer()
    {
        var preparedBlog = CreatePreparedBlog();
        preparedBlog.WriteSentence(ClockTower, "Kazaljke sata su obrnute.");

        var blog = preparedBlog.Publish();

        blog.Sections[1].KeyPointName.Should().Be("Sahat kula");
        blog.Sections[1].Location.Should().BeNull();
        blog.Sections[0].Location.Should().Be(new KeyPointLocation(45.2524, 19.8622));
    }
}
