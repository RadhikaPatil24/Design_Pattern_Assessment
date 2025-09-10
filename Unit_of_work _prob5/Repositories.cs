using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unit_of_work__prob5.Model;
using Unit_of_work__prob5.Data;

namespace Unit_of_work__prob5
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
    }

    public interface IOrderItemRepository
    {
        Task AddRangeAsync(IEnumerable<OrderItem> items);
    }

    // Implementations
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;
        public OrderRepository(AppDbContext context) => _context = context;

        public async Task AddAsync(Order order) => await _context.Orders.AddAsync(order);
    }

    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly AppDbContext _context;
        public OrderItemRepository(AppDbContext context) => _context = context;

        public async Task AddRangeAsync(IEnumerable<OrderItem> items) => await _context.OrderItems.AddRangeAsync(items);
    }

}
