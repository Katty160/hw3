using AutoMapper;
using Shop.Domain.Interfaces.Repositories;
using Shop.Domain.Models;
using Shop.WebApi.Requests;
using Shop.WebApi.Responses;

namespace Shop.WebApi.Services
{
    public class ToyService
    {
        private readonly IToyRepository _toyRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<ToyService> _logger;

        public ToyService(
            IToyRepository toyRepository,
            IMapper mapper,
            ILogger<ToyService> logger)
        {
            _toyRepository = toyRepository;
            _mapper = mapper;
            _logger = logger;
        }

        // ================= GET BY ID =================
        public async Task<ToyResponse> GetToyById(int id)
        {
            try
            {
                var toy = await _toyRepository.Get(id);
                return _mapper.Map<ToyResponse>(toy);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting toy with id {Id}", id);
                throw;
            }
        }

        // ================= CREATE =================
        public async Task<ToyResponse> AddToy(ToyRequest request)
        {
            try
            {
                var toy = _mapper.Map<Toy>(request);
                var toyFromDb = await _toyRepository.Add(toy);

                return _mapper.Map<ToyResponse>(toyFromDb);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating toy");
                throw;
            }
        }
    }
}
