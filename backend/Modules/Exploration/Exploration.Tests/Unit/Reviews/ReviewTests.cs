using Exploration.Domain.Reviews;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.Reviews;

public class ReviewTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Review_with_an_empty_comment_is_rejected(string comment)
    {
        var creation = () => new Review(WellKnownUsers.Explorer, Guid.NewGuid(), new Rating(4), comment, [], 50);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Editing_changes_the_rating_comment_images_and_time_of_the_last_change_and_keeps_the_creation_time_and_recorded_percentage()
    {
        var review = new Review(WellKnownUsers.Explorer, Guid.NewGuid(), new Rating(2), "Moglo je bolje.", ["/images/exploration/stara.jpg"], 50);
        var createdAt = review.CreatedAt;
        var updatedAt = review.UpdatedAt;

        review.Edit(new Rating(5), "Ipak odlično.", ["/images/exploration/nova.jpg"]);

        review.Rating.Should().Be(new Rating(5));
        review.Comment.Should().Be("Ipak odlično.");
        review.Images.Should().Equal("/images/exploration/nova.jpg");
        review.UpdatedAt.Should().BeOnOrAfter(updatedAt);
        review.CreatedAt.Should().Be(createdAt);
        review.CompletionPercentage.Should().Be(50);
    }
}
