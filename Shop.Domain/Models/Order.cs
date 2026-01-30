using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Domain.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public List<OrderItem> Items { get; set; } = new();
        public decimal TotalPrice => Items.Sum(i => i.TotalPrice);
        public int TotalItems => Items.Sum(i => i.Quantity);
        public OrderStatus Status { get; set; } = OrderStatus.Created;
    }

    public enum OrderStatus
    {
        Created,
        Paid,
        Shipped,
        Completed,
        Cancelled
    }
}
