using Shop.Domain.Interfaces.Repositories.Base;
using Shop.Domain.Models;

namespace Shop.Domain.Interfaces.Repositories
{
    public interface IOrderItemRepository : IBaseRepository<OrderItem>
    {
        Task<IEnumerable<OrderItem>> GetByOrderIdAsync(int orderId);
        Task<OrderItem?> GetAsync(int orderId, int toyId);

        Task DeleteAsync(int orderId, int toyId);
    }
}
