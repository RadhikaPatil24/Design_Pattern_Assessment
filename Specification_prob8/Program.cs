using Specification_prob8;
using System;
using System.Threading.Tasks;
using Specification_prob8.Data;
using Specification_prob8.Model;

class Program
{
    static async Task Main(string[] args)
    {
        using var context = new AppDbContext();
        var repository = new ProductRepository(context);

        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("\n==== Product Menu ====");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. Show Products under 2000");
            Console.WriteLine("3. Show All Products");
            Console.WriteLine("4. Exit");
            Console.Write("Choose option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await AddProduct(context);
                    break;

                case "2":
                    var spec = new PriceLessThanSpecification(2000);
                    var cheapProducts = await repository.FindAsync(spec);
                    Console.WriteLine("\nProducts under 2000: ");
                    foreach (var p in cheapProducts)
                        Console.WriteLine($"{p.Id} - {p.Name} ({p.Price})");
                    break;

                case "3":
                    var allProducts = await repository.GetAllAsync();
                    Console.WriteLine("\nAll Products: ");
                    foreach (var p in allProducts)
                        Console.WriteLine($"{p.Id} - {p.Name} ({p.Price})");
                    break;

                case "4":
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }

    static async Task AddProduct(AppDbContext context)
    {
        Console.Write("Enter Product Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Price: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal price))
        {
            Console.WriteLine("Invalid price!");
            return;
        }

        context.Products.Add(new Product { Name = name, Price = price });
        await context.SaveChangesAsync();
        Console.WriteLine("Product added successfully!");
    }
}
