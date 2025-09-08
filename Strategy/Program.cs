using Strategy;
using System;

class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Enter price: ");
        string? priceInput = Console.ReadLine();

        if (!double.TryParse(priceInput, out double price) || price <= 0)
        {
            Console.WriteLine("Invalid price.");
            return;
        }

        Console.Write("Enter discount type (Festival / Regular): ");
        string? discountType = Console.ReadLine();

        IDiscountStrategy strategy;

        if (discountType == "Festival")
        {
            strategy = new FestivalDiscount();
        }
        else if (discountType == "Regular")
        {
            strategy = new RegularDiscount();
        }
        else
        {
            Console.WriteLine("Unknown discount type.");
            return;
        }

        DiscountContext context = new DiscountContext(strategy);
        double finalPrice = context.GetFinalPrice(price);

        Console.WriteLine("Final Price: " + finalPrice);
    }
}
