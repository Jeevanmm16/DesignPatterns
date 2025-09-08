using System;
using System.Globalization;
using SpecEf.Data;
using SpecEf.Model;
using SpecEf.Repository;

internal class Program
{
    private static void Main(string[] args)
    {
      
        using var db = new AppDbContext();
        var repo = new ProductRepository(db);

        while (true)
        {
            Console.WriteLine("\n==== Product Menu ====");
            Console.WriteLine("1) Get all products");
            Console.WriteLine("2) Cheap products (below a price)");
            Console.WriteLine("3) Add product");
            Console.WriteLine("4) Exit");
            Console.Write("Choose an option (1-4): ");

            var choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    SafeRun(() => repo.GetAllProducts());
                    break;

                case "2":
                    {
                        double price = ReadPositiveDouble("Enter max price (e.g., 1999.99): ");
                        SafeRun(() => repo.CheapProducts(price));
                        break;
                    }

                case "3":
                    {
                        string name = ReadNonEmptyString("Enter product name: ");
                        double price = ReadPositiveDouble("Enter product price: ");
                        var product = new Product
                        {
                            Name = name,
                            Price = price
                        };
                        SafeRun(() => repo.AddProduct(product), successMessage: "✅ Product added successfully.");
                        break;
                    }

                case "4":
                    Console.WriteLine("Goodbye!");
                    return;

                default:
                    Console.WriteLine("Invalid option. Please enter 1, 2, 3, or 4.");
                    break;
            }
        }
    }

    // --- Helpers ---

    private static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = (Console.ReadLine() ?? "").Trim();
            if (!string.IsNullOrWhiteSpace(input))
                return input;

            Console.WriteLine("Value cannot be empty. Please try again.");
        }
    }

    private static double ReadPositiveDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = (Console.ReadLine() ?? "").Trim();

            if (double.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) && value > 0)
                return value;

            Console.WriteLine("Please enter a valid number greater than 0 (use '.' as decimal separator).");
        }
    }

    /// <summary>
    /// Wraps repository calls with basic exception handling and optional success message.
    /// </summary>
    private static void SafeRun(Action action, string? successMessage = null)
    {
        try
        {
            action();
            if (!string.IsNullOrWhiteSpace(successMessage))
                Console.WriteLine(successMessage);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Operation failed: {ex.Message}");
        }
    }
}
