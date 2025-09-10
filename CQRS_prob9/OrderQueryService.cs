using CQRS_prob9.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_prob9
{
    public class OrderQueryService
    {
        private readonly ReadDbContext _context;

        public OrderQueryService(ReadDbContext context)
        {
            _context = context;
        }

        public async Task<string> GetOrderByIdAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return "Order not found!";

            var itemsCount = order.Items.Split(',').Length;
            return $"Order with {itemsCount} items, Total {order.Total}";
        }
    }

}
