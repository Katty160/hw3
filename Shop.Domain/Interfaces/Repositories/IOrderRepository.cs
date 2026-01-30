using Shop.Domain.Interfaces.Repositories.Base;
using Shop.Domain.Models;

namespace Shop.Domain.Interfaces.Repositories
{
    public interface IOrderRepository : IBaseRepository<Order>
    {
        Task<IEnumerable<Order>> GetAllAsync();
        Task<Order?> GetByIdAsync(int id);

        Task<IEnumerable<Order>> GetByStatusAsync(OrderStatus status);
        Task<IEnumerable<Order>> GetByDateRangeAsync(DateTime from, DateTime to);

        Task AddItemAsync(int orderId, OrderItem item);
        Task RemoveItemAsync(int orderId, int toyId);
    }
}

