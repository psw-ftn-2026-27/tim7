using Exploration.Application.PostcardSending;

namespace Exploration.Application.Postcards;

public interface IPostcardReadRepository
{
    Task<PostcardDto?> GetByIdAsync(Guid id);
    Task<List<MyPostcardDto>> GetByTouristAsync(Guid touristId);
}
