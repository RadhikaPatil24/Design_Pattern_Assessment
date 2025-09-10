using Microsoft.Extensions.Options;
using Unit_of_work__prob5;
using Unit_of_work__prob5.Data;

using Microsoft.EntityFrameworkCore;

class Program
{
    static async Task Main(string[] args)
    {
        

        using var context = new AppDbContext();
        using var unitOfWork = new UnitOfWork(context);
        var service = new OrderService(unitOfWork);

        while (true)
        {
            Console.WriteLine("\n--- Menu ---");
            Console.WriteLine("1) Place Order");
            Console.WriteLine("2) Exit");
            Console.Write("Enter choice: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await service.PlaceOrder();
                    break;

                case "2":
                    Console.WriteLine("Exiting program...");
                    return;

                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
        }
    }
}


