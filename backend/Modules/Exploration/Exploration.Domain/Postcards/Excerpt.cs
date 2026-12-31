using Shared.Domain.Exceptions;

namespace Exploration.Domain.Postcards;

// An unbroken part of a key point's story, the only part of it that a postcard shows.
public sealed record Excerpt
{
    private const int MaximumLength = 300;

    public string Text { get; private init; }

    private Excerpt()
    {
        Text = null!;
    }

    public Excerpt(string story, string selection)
    {
        if (!story.Contains(selection, StringComparison.Ordinal))
        {
            throw new DomainException("An excerpt must be a part of the key point's story.");
        }
        if (selection.Length > MaximumLength)
        {
            throw new DomainException($"An excerpt cannot be longer than {MaximumLength} characters.");
        }

        Text = selection;
    }

    public static Excerpt BeginningOf(string story)
    {
        if (story.Length <= MaximumLength)
        {
            return new Excerpt(story, story);
        }

        // An emoji takes two chars; cutting between them would leave text the database cannot store.
        var length = char.IsHighSurrogate(story[MaximumLength - 1]) ? MaximumLength - 1 : MaximumLength;
        return new Excerpt(story, story[..length]);
    }
}
