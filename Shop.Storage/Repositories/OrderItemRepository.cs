using Shop.Storage.Repositories.Base;
using Shop.Domain.Interfaces.Repositories;
using Shop.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Shop.Storage.Repositories
{
    public class OrderItemRepository : BaseRepository<OrderItem>, IOrderItemRepository
    {
        public OrderItemRepository(ShopContext context) : base(context)
        {
        }

        public async Task<IEnumerable<OrderItem>> GetByOrderIdAsync(int orderId)
        {
            return await _context.OrderItems
                .Where(i => i.OrderId == orderId)
                .ToListAsync();
        }

        public async Task<OrderItem?> GetAsync(int orderId, int toyId)
        {
            return await _context.OrderItems
                .FirstOrDefaultAsync(i => i.OrderId == orderId && i.ToyId == toyId);
        }

        public async Task DeleteAsync(int orderId, int toyId)
        {
            var item = await GetAsync(orderId, toyId);

            if (item != null)
            {
                _context.OrderItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }
    }
}
