using Exploration.Domain.Postcards;

namespace Exploration.Application.Postcards;

public interface IPostcardRepository
{
    Task<Postcard?> GetByIdAsync(Guid id);
    Task<List<Postcard>> GetByTourAsync(Guid tourId);
    void Add(Postcard postcard);
}
