namespace Exploration.Contracts;

// Where a tour is: the location of its first public key point.
public sealed record TourLocationDto(Guid TourId, double Latitude, double Longitude);
