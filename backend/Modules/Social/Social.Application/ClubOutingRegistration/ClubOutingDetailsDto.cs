using Social.Domain.ClubOutings;

namespace Social.Application.ClubOutingRegistration;

// HasTour tells whether the viewer may go on the tour: they purchased it or it is free.
public sealed record ClubOutingDetailsDto(
    Guid Id,
    Guid ClubId,
    Guid TourId,
    string TourName,
    DateTime DepartureAt,
    ClubOutingStatus Status,
    int RegistrationCount,
    bool IsRegistered,
    bool HasTour,
    List<OutingRegistrantDto> Registrants);
