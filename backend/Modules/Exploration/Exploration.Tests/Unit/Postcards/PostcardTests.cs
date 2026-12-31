using Exploration.Domain.Postcards;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.Postcards;

public class PostcardTests
{
    private static Postcard CreatePostcard(string message)
    {
        return new Postcard(WellKnownUsers.Explorer, Guid.NewGuid(), Guid.NewGuid(), "Sahat kula", new Location(45.25, 19.86), "/images/exploration/tacka.jpg", Excerpt.BeginningOf("Priča o kuli."), message);
    }

    [Fact]
    public void Message_of_200_characters_is_accepted()
    {
        var message = new string('p', 200);

        var postcard = CreatePostcard(message);

        postcard.Message.Should().Be(message);
    }

    [Fact]
    public void Message_of_201_characters_is_rejected()
    {
        var create = () => CreatePostcard(new string('p', 201));

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void First_opening_is_recorded_with_its_time()
    {
        var postcard = CreatePostcard("Pozdrav!");
        var openedAt = postcard.CreatedAt.AddHours(1);

        postcard.Open(null, openedAt);

        postcard.OpenedAt.Should().Be(openedAt);
    }

    [Fact]
    public void Later_opening_does_not_change_the_time_of_the_first_one()
    {
        var postcard = CreatePostcard("Pozdrav!");
        var firstOpenedAt = postcard.CreatedAt.AddHours(1);
        postcard.Open(null, firstOpenedAt);

        postcard.Open(WellKnownUsers.SecondExplorer, firstOpenedAt.AddHours(1));

        postcard.OpenedAt.Should().Be(firstOpenedAt);
    }

    [Fact]
    public void Opening_by_the_tourist_who_made_the_postcard_is_not_recorded()
    {
        var postcard = CreatePostcard("Pozdrav!");

        postcard.Open(WellKnownUsers.Explorer, postcard.CreatedAt.AddHours(1));

        postcard.OpenedAt.Should().BeNull();
    }
}
