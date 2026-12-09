namespace Exploration.Contracts;

public interface IExplorationApi
{
    Task<TourForSaleDto?> GetTourForSaleAsync(Guid tourId);

    // Only the author's published paid tours, the ones a buyer can actually pay for.
    Task<List<TourForSaleDto>> GetToursForSaleByAuthorAsync(Guid authorId);
}
