namespace Exploration.Contracts;

public interface IExplorationApi
{
    Task<TourForSaleDto?> GetTourForSaleAsync(Guid tourId);

    // Only the author's published paid tours, the ones a buyer can actually pay for.
    Task<List<TourForSaleDto>> GetToursForSaleByAuthorAsync(Guid authorId);

    // Only published tours whose name contains the given text; a blank name returns all published tours.
    Task<TourSummaryPage> GetPublishedToursAsync(string? name, int page, int pageSize);

    // Tours in any status; an ID with no tour is left out, no error.
    Task<List<TourSummaryDto>> GetToursByIdsAsync(List<Guid> tourIds);

    // Tours in any status; an ID with no tour and a tour with no public key point are left out, no error.
    Task<List<TourLocationDto>> GetTourLocationsAsync(List<Guid> tourIds);

    // Counts only the key points completed up to the given UTC time; null when the tour does not exist.
    Task<TouristProgressDto?> GetTouristProgressAsync(Guid touristId, Guid tourId, DateTime until);
}
