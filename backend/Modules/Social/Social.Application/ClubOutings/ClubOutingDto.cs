using Social.Domain.ClubOutings;

namespace Social.Application.ClubOutings;

public sealed record ClubOutingDto(
    Guid Id,
    Guid TourId,
    string TourName,
    DateTime DepartureAt,
    ClubOutingStatus Status,
    int RegistrationCount,
    bool IsRegistered);
