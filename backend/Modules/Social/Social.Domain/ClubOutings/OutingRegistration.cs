namespace Social.Domain.ClubOutings;

public sealed record OutingRegistration
{
    public Guid UserId { get; private init; }
    public DateTime RegisteredAt { get; private init; }

    private OutingRegistration() { }

    public OutingRegistration(Guid userId, DateTime registeredAt)
    {
        UserId = userId;
        RegisteredAt = registeredAt;
    }
}
