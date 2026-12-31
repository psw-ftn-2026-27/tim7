namespace Exploration.Application.PostcardSending;

// Bound from the form fields of a multipart request; the optional photo travels beside it as a file.
public sealed record CreatePostcardDto(string? Excerpt, string? Message);
