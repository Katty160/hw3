using Shop.Domain.Interfaces.Repositories;
using Shop.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Shop.Storage.Repositories.Base;

namespace Shop.Storage.Repositories
{
    public class OrderRepository : BaseRepository<Order>, IOrderRepository
    {
        public OrderRepository(ShopContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _context.Orders
                .Include(o => o.Items)
                .ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IEnumerable<Order>> GetByStatusAsync(OrderStatus status)
        {
            return await _context.Orders
                .Where(o => o.Status == status)
                .Include(o => o.Items)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetByDateRangeAsync(DateTime from, DateTime to)
        {
            return await _context.Orders
                .Where(o => o.OrderDate >= from && o.OrderDate <= to)
                .Include(o => o.Items)
                .ToListAsync();
        }

        public async Task AddItemAsync(int orderId, OrderItem item)
        {
            item.OrderId = orderId;
            await _context.OrderItems.AddAsync(item);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveItemAsync(int orderId, int toyId)
        {
            var item = await _context.OrderItems
                .FirstOrDefaultAsync(i => i.OrderId == orderId && i.ToyId == toyId);

            if (item != null)
            {
                _context.OrderItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }
    }
}
