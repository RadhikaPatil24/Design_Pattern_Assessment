// Step 4: Program.cs
using Strategy_prob6;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter Price:");
        decimal price = Convert.ToDecimal(Console.ReadLine());

        Console.WriteLine("Enter Discount Type (Festival / Regular):");
        string discountType = Console.ReadLine();

        IDiscountStrategy strategy;

        switch (discountType.ToLower())
        {
            case "festival":
                strategy = new FestivalDiscount();
                break;
            case "regular":
                strategy = new RegularDiscount();
                break;
            default:
                Console.WriteLine("Invalid discount type. Applying no discount.");
                strategy = new RegularDiscount(); // fallback
                break;
        }

        ShoppingCart cart = new ShoppingCart(strategy);
        decimal finalPrice = cart.CalculatePrice(price);

        Console.WriteLine($"Final Price: {finalPrice}");
    }
}