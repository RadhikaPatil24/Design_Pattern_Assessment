using Factory_prob4;
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Choose Shape:");
        Console.WriteLine("1. Circle");
        Console.WriteLine("2. Square");

        string choice = Console.ReadLine();

        string shapeInput = choice switch
        {
            "1" => "Circle",
            "2" => "Square",
            _ => "Invalid"
        };

        if (shapeInput == "Invalid")
        {
            Console.WriteLine("Invalid choice!");
            return;
        }

        IShape shape = ShapeFactory.GetShape(shapeInput);
        shape.Draw();
    }
}

