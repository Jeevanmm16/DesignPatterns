using FPattern;
using System.Transactions;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Enter the shape you want to draw: 1.Circle / 2.Square");
        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Invalid input. Please enter 1 or 2.");
            return;
        }

        IShape shape;

        switch (input)
        {
            case "1":
                shape = Factory.Create("circle");
                break;

            case "2":
                shape = Factory.Create("square");
                break;

            default:
                Console.WriteLine("Invalid choice. Please enter 1 or 2.");
                return;
        }

        // Call Draw() on the selected shape
        shape.Draw();
    }

}