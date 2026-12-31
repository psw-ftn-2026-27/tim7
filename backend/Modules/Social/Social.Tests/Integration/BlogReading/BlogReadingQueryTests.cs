using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Domain;
using Shared.Tests;
using Social.Application.BlogReading;
using Social.Application.Blogs;
using Social.Domain.Blogs;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.BlogReading;

public class BlogReadingQueryTests : BaseIntegrationTest
{
    public BlogReadingQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Published_and_archived_blogs_are_listed_and_drafts_are_not()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var page = await client.GetFromJsonAsync<PageResult<BlogListItemDto>>("/api/social/blogs/visible?pageSize=100", JsonOptions);

        var blogs = page!.Items.Select(item => item.Blog).ToList();
        blogs.Should().OnlyContain(blog => blog.Status == BlogStatus.Published || blog.Status == BlogStatus.Archived);
        blogs.Should().Contain(blog => blog.Id == BlogSeed.PublishedRiverbank.Id);
        blogs.Should().Contain(blog => blog.Id == BlogSeed.ArchivedDanubeCruise.Id);
        blogs.Should().NotContain(blog => blog.Id == BlogSeed.FortressImpressions.Id);
        page.TotalCount.Should().Be(BlogSeed.All.Count(blog => blog.Status == BlogStatus.Published || blog.Status == BlogStatus.Archived));
    }

    [Fact]
    public async Task Archived_blog_can_be_read()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var blog = await client.GetFromJsonAsync<BlogDto>(
            $"/api/social/blogs/{BlogSeed.ArchivedDanubeCruise.Id}", JsonOptions);

        blog!.Id.Should().Be(BlogSeed.ArchivedDanubeCruise.Id);
        blog.Status.Should().Be(BlogStatus.Archived);
    }

    [Fact]
    public async Task Published_blog_is_shown_with_its_comments()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var blog = await client.GetFromJsonAsync<BlogDto>(
            $"/api/social/blogs/{BlogSeed.CommentedMuseumVisit.Id}", JsonOptions);

        blog!.Id.Should().Be(BlogSeed.CommentedMuseumVisit.Id);
        blog.Title.Should().Be(BlogSeed.CommentedMuseumVisit.Title);
        blog.Status.Should().Be(BlogStatus.Published);
        blog.Comments.Should().ContainSingle(comment => comment.UserId == WellKnownUsers.Administrator);
    }

    [Fact]
    public async Task Blog_is_read_with_the_e_mail_of_each_commenter_and_the_time_of_the_last_edit()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var unedited = BlogSeed.CommentedByDemoUsers.Comments[0];
        var edited = BlogSeed.CommentedByDemoUsers.Comments[1];

        var blog = await client.GetFromJsonAsync<BlogDto>(
            $"/api/social/blogs/{BlogSeed.CommentedByDemoUsers.Id}", JsonOptions);

        var uneditedDto = blog!.Comments.Single(comment => comment.Id == unedited.Id);
        uneditedDto.UserEmail.Should().Be("explorer1@explorer.dev");
        uneditedDto.LastModifiedAt.Should().BeNull();
        var editedDto = blog.Comments.Single(comment => comment.Id == edited.Id);
        editedDto.UserEmail.Should().Be("explorer2@explorer.dev");
        editedDto.Text.Should().Be(edited.Text);
        editedDto.LastModifiedAt.Should().BeCloseTo(edited.LastModifiedAt!.Value, TimeSpan.FromMilliseconds(1));
    }

    [Fact]
    public async Task Tour_blog_is_read_with_its_sections_in_the_order_of_the_tour_and_without_the_location_of_a_key_point_that_is_not_public()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var tourBlog = BlogSeed.ExplorersPublishedFortressTourWithNonPublicClockTower;
        var plateau = tourBlog.Sections[0];
        var clockTower = tourBlog.Sections[1];
        var keyPointNames = tourBlog.Sections.Select(section => section.KeyPointName).ToList();

        var blog = await client.GetFromJsonAsync<BlogDto>($"/api/social/blogs/{tourBlog.Id}", JsonOptions);
        var page = await client.GetFromJsonAsync<PageResult<BlogListItemDto>>("/api/social/blogs/visible?pageSize=100", JsonOptions);

        var listedBlog = page!.Items.Single(item => item.Blog.Id == tourBlog.Id).Blog;
        listedBlog.Sections.Select(section => section.KeyPointName).Should().Equal(keyPointNames);
        blog!.TourId.Should().Be(tourBlog.TourId);
        blog.Sections.Select(section => section.KeyPointName).Should().Equal(keyPointNames);
        blog.Sections[0].Images.Should().Equal(plateau.Images);
        blog.Sections[0].Location.Should().BeEquivalentTo(plateau.Location);
        blog.Sections[1].Sentence.Should().Be(clockTower.Sentence);
        blog.Sections[1].Location.Should().BeNull();
    }

    [Fact]
    public async Task Draft_blog_cannot_be_read()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync($"/api/social/blogs/{BlogSeed.FortressImpressions.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Unknown_blog_cannot_be_read()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync($"/api/social/blogs/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_read_a_blog()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/social/blogs/{BlogSeed.PublishedRiverbank.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Blog_is_read_with_its_score_and_the_vote_of_its_reader()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var blog = await client.GetFromJsonAsync<BlogDto>(
            $"/api/social/blogs/{BlogSeed.VotedLakeTrip.Id}", JsonOptions);

        blog!.Score.Should().Be(ScoreOf(BlogSeed.VotedLakeTrip));
        blog.MyVote.Should().Be(BlogSeed.VotedLakeTrip.Votes.Single(vote => vote.UserId == WellKnownUsers.Administrator).Type);
    }

    [Fact]
    public async Task Every_listed_blog_carries_its_score()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var page = await client.GetFromJsonAsync<PageResult<BlogListItemDto>>("/api/social/blogs/visible?pageSize=100", JsonOptions);

        var blogs = page!.Items.Select(item => item.Blog).ToList();
        blogs.Should().Contain(blog => blog.Id == BlogSeed.VotedLakeTrip.Id);
        blogs.Should().OnlyContain(blog => blog.Score == ScoreOf(BlogSeed.All.Single(seed => seed.Id == blog.Id)));
    }

    [Fact]
    public async Task Pending_join_request_and_closed_club_do_not_put_the_author_among_club_members()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var blogs = await client.GetFromJsonAsync<PageResult<BlogListItemDto>>("/api/social/blogs/by-city?city=Sombor", JsonOptions);

        var walk = blogs!.Items.Single(cityBlog => cityBlog.Blog.Id == BlogSeed.SecondExplorersPublishedSomborWalk.Id);
        walk.Section.Should().NotBe(BlogListSection.Club);
        walk.ClubName.Should().BeNull();
    }

    [Fact]
    public async Task City_list_shows_club_members_then_locals_then_others_and_a_club_member_who_is_also_local_only_once()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        Guid[] expectedOrder =
        [
            BlogSeed.DemoExplorer1sPublishedNoviSadWalk.Id,
            BlogSeed.DemoAdministrator1sPublishedNoviSadMarket.Id,
            BlogSeed.DemoExplorer3sUpvotedPublishedNoviSadVisit.Id
        ];

        var blogs = await client.GetFromJsonAsync<PageResult<BlogListItemDto>>("/api/social/blogs/by-city?city=Novi%20Sad", JsonOptions);

        var listed = blogs!.Items.Where(cityBlog => expectedOrder.Contains(cityBlog.Blog.Id)).ToList();
        listed.Select(cityBlog => cityBlog.Blog.Id).Should().Equal(expectedOrder);
        listed.Select(cityBlog => cityBlog.Section).Should().Equal(BlogListSection.Club, BlogListSection.Local, BlogListSection.Other);
        listed[0].ClubName.Should().BeOneOf(ClubSeed.WalkersWithDemoMember.Name, ClubSeed.SingersWithDemoMemberAndDemoInvitation.Name);
    }

    [Fact]
    public async Task List_of_all_blogs_with_a_category_shows_only_visible_blogs_with_that_category()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var expectedIds = BlogSeed.All
            .Where(blog => blog.Status == BlogStatus.Published || blog.Status == BlogStatus.Archived)
            .Where(blog => blog.Categories.Contains(BlogCategory.Food))
            .Select(blog => blog.Id)
            .ToList();

        var page = await client.GetFromJsonAsync<PageResult<BlogListItemDto>>("/api/social/blogs/visible?category=Food&pageSize=100", JsonOptions);

        var blogs = page!.Items.Select(item => item.Blog).ToList();
        blogs.Select(blog => blog.Id).Should().BeEquivalentTo(expectedIds);
        blogs.Should().OnlyContain(blog => blog.Categories.Contains(BlogCategory.Food));
        blogs.Should().NotContain(blog => blog.Id == BlogSeed.PublishedRiverbank.Id);
        blogs.Should().NotContain(blog => blog.Id == BlogSeed.DemoExplorer1sPublishedNoviSadNightlifeTour.Id);
        page.TotalCount.Should().Be(expectedIds.Count);
    }

    [Fact]
    public async Task City_list_with_a_category_keeps_the_order_of_its_sections()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        Guid[] expectedOrder =
        [
            BlogSeed.DemoExplorer1sPublishedNoviSadFoodAndCultureWalk.Id,
            BlogSeed.DemoAdministrator1sPublishedNoviSadFoodMarket.Id,
            BlogSeed.DemoExplorer3sPublishedNoviSadFoodVisit.Id
        ];

        var blogs = await client.GetFromJsonAsync<PageResult<BlogListItemDto>>("/api/social/blogs/by-city?city=Novi%20Sad&category=Food", JsonOptions);

        blogs!.Items.Select(cityBlog => cityBlog.Blog.Id).Should().Equal(expectedOrder);
        blogs.Items.Select(cityBlog => cityBlog.Section).Should().Equal(BlogListSection.Club, BlogListSection.Local, BlogListSection.Other);
        blogs.TotalCount.Should().Be(expectedOrder.Length);
    }

    [Fact]
    public async Task List_of_all_blogs_shows_blogs_by_members_of_the_readers_clubs_first_and_marks_them()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var page = await client.GetFromJsonAsync<PageResult<BlogListItemDto>>("/api/social/blogs/visible?pageSize=100", JsonOptions);

        var sections = page!.Items.Select(item => item.Section).ToList();
        sections.Should().BeInAscendingOrder();
        sections.Should().NotContain(BlogListSection.Local);
        var clubmatesWalk = page.Items.Single(item => item.Blog.Id == BlogSeed.DemoExplorer1sPublishedNoviSadWalk.Id);
        clubmatesWalk.Section.Should().Be(BlogListSection.Club);
        clubmatesWalk.ClubName.Should().BeOneOf(ClubSeed.WalkersWithDemoMember.Name, ClubSeed.SingersWithDemoMemberAndDemoInvitation.Name);
    }

    private static int ScoreOf(Blog blog) =>
        blog.Votes.Count(vote => vote.Type == BlogVoteType.Upvote) - blog.Votes.Count(vote => vote.Type == BlogVoteType.Downvote);
}
