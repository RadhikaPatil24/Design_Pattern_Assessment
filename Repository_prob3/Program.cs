using Repository_prob3;
using Repository_prob3.Model;
using Repository_prob3.Data;
using System;

class Program
{
    static void Main(string[] args)
    {
        var productRepo = new ProductRepository(new AppDbContext());

        bool running = true;
        while (running)
        {
            Console.WriteLine("\nChoose an option:");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. Get All Products");
            Console.WriteLine("3. Get Product By Id");
            Console.WriteLine("4. Exit");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("Enter product name:");
                    string name = Console.ReadLine() ?? "";

                    Console.WriteLine("Enter price:");
                    decimal price = Convert.ToDecimal(Console.ReadLine());

                    productRepo.AddProduct(new Product { Name = name, Price = price });
                    Console.WriteLine("Product added successfully!");
                    break;

                case "2":
                    Console.WriteLine("GetAllProducts: ");
                    foreach (var product in productRepo.GetAllProducts())
                    {
                        Console.WriteLine($"{product.Id}: {product.Name} - {product.Price}");
                    }
                    break;

                case "3":
                    Console.WriteLine("Enter Product Id:");
                    int id = Convert.ToInt32(Console.ReadLine());
                    var productById = productRepo.GetProductById(id);

                    if (productById != null)
                        Console.WriteLine($"GetProductById({id}) : {productById.Name} - {productById.Price}");
                    else
                        Console.WriteLine("Product not found");
                    break;

                case "4":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
        }
    }
}

