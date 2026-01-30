using Shop.Domain.Interfaces.Repositories;
using Shop.Domain.Interfaces.Services;
using Shop.Domain.Models;

namespace Shop.Storage.Services1
{
    public class ToyService : IToyService
    {
        private readonly IToyRepository _repo;

        public ToyService(IToyRepository repo)
        {
            _repo = repo;
        }

        public Task<IEnumerable<Toy>> GetAsync(ToyFilter filter)
            => _repo.GetFilteredAsync(filter);
    }
}
