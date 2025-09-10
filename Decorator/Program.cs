using Decorator;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter product name:");
        string product = Console.ReadLine();

        Console.WriteLine("Enter product price:");
        decimal price = Convert.ToDecimal(Console.ReadLine());

        Console.WriteLine("Do you want gift wrap? (yes/no):");
        string wrapChoice = Console.ReadLine()?.ToLower();

        // Create basic order
        IOrder order = new BasicOrder(product, price);

        // If gift wrap selected, decorate order
        if (wrapChoice == "yes")
        {
            order = new GiftWrapDecorator(order);
        }

        Console.WriteLine(order.GetDescription());
        Console.WriteLine($"Total: {order.GetCost()}");
    }
}
