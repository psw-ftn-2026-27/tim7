namespace Exploration.Application.PostcardSending;

public sealed record MyPostcardDto(Guid Id, string KeyPointName, string Image, bool IsOpened);
