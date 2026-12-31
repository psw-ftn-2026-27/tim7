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
}
