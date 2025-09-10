using CQRS_prob9;
using CQRS_prob9.Data;

class Program
{
    static async Task Main(string[] args)
    {
        using var writeDb = new WriteDbContext();
        using var readDb = new ReadDbContext();

        await writeDb.Database.EnsureCreatedAsync();
        await readDb.Database.EnsureCreatedAsync();

        var commandService = new OrderCommandService(writeDb, readDb);
        var queryService = new OrderQueryService(readDb);

        // 1. User input
        Console.WriteLine("Enter number of items:");
        int itemCount = int.Parse(Console.ReadLine()!);

        var items = new List<string>();
        for (int i = 1; i <= itemCount; i++)
        {
            Console.Write($"Enter item {i}: ");
            items.Add(Console.ReadLine()!);
        }

        Console.Write("Enter total price: ");
        decimal total = decimal.Parse(Console.ReadLine()!);

        Console.WriteLine(await commandService.PlaceOrderAsync(items, total));

        Console.Write("Enter Order Id to view: ");
        int orderId = int.Parse(Console.ReadLine()!);

        Console.WriteLine(await queryService.GetOrderByIdAsync(orderId));
    }
}
