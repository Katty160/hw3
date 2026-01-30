using Shop.Domain.Interfaces.Repositories.Base;
using Shop.Domain.Models;

namespace Shop.Domain.Interfaces.Repositories
{
    public interface IToyRepository : IBaseRepository<Toy>
    {
        Task<IEnumerable<Toy>> GetAllAsync();
        Task<IEnumerable<Toy>> GetFilteredAsync(ToyFilter filter);
    }

}

