using Exploration.Domain.Postcards;

namespace Exploration.Application.Postcards;

public interface IPostcardRepository
{
    void Add(Postcard postcard);
}
