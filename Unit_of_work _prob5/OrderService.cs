using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unit_of_work__prob5.Model;

namespace Unit_of_work__prob5
{
    public class OrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task PlaceOrder()
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                // Ask customer name
                Console.Write("Enter customer name: ");
                var customerName = Console.ReadLine();

                var order = new Order { CustomerName = customerName };
                await _unitOfWork.Orders.AddAsync(order);

                // Ask how many items
                Console.Write("Enter number of products: ");
                int productCount = int.Parse(Console.ReadLine());

                var items = new List<OrderItem>();
                for (int i = 1; i <= productCount; i++)
                {
                    Console.WriteLine($"\n--- Product {i} ---");

                    Console.Write("Enter product name: ");
                    string productName = Console.ReadLine();

                    Console.Write("Enter quantity: ");
                    int quantity = int.Parse(Console.ReadLine());

                    Console.Write("Enter price: ");
                    decimal price = decimal.Parse(Console.ReadLine());

                    items.Add(new OrderItem
                    {
                        ProductName = productName,
                        Quantity = quantity,
                        Price = price,
                        Order = order
                    });
                }

                await _unitOfWork.OrderItems.AddRangeAsync(items);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                Console.WriteLine($"\n Order saved successfully with {items.Count} items!");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                Console.WriteLine($" Failed to save order. Transaction rolled back. Error: {ex.Message}");
            }
        }
    }

}
