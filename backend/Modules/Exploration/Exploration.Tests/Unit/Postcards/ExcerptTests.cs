using Exploration.Domain.Postcards;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Exploration.Tests.Unit.Postcards;

public class ExcerptTests
{
    [Fact]
    public void Excerpt_of_300_characters_is_accepted()
    {
        var story = new string('p', 400);
        var selection = new string('p', 300);

        var excerpt = new Excerpt(story, selection);

        excerpt.Text.Should().Be(selection);
    }

    [Fact]
    public void Excerpt_of_301_characters_is_rejected()
    {
        var story = new string('p', 400);
        var selection = new string('p', 301);

        var create = () => new Excerpt(story, selection);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void Text_that_is_not_a_part_of_the_story_is_rejected()
    {
        var create = () => new Excerpt("Tvrđava čuva grad sa druge obale.", "Tvrđava čuva reku");

        create.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(299, 299)]
    [InlineData(300, 300)]
    [InlineData(301, 300)]
    public void Beginning_of_the_story_has_at_most_300_characters(int storyLength, int expectedLength)
    {
        var story = string.Concat(Enumerable.Range(0, 200).Select(number => $"{number} "))[..storyLength];

        var excerpt = Excerpt.BeginningOf(story);

        excerpt.Text.Should().Be(story[..expectedLength]);
    }

    [Fact]
    public void Beginning_of_the_story_does_not_end_in_the_middle_of_an_emoji()
    {
        var textBeforeEmoji = new string('p', 299);

        var excerpt = Excerpt.BeginningOf(textBeforeEmoji + "🏰 tvrđava");

        excerpt.Text.Should().Be(textBeforeEmoji);
    }
}
