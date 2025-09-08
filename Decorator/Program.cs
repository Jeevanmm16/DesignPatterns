internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Enter product name: ");
        string product = Console.ReadLine();

        decimal price = 0;
        while (true)
        {
            Console.Write("Enter product price: ");
            if (decimal.TryParse(Console.ReadLine(), out price) && price > 0)
                break;
            Console.WriteLine("Invalid price. Please enter a positive number.");
        }


        Console.Write("Do you want gift wrap (yes/no): ");
        string giftInput = Console.ReadLine();
        bool giftWrap = giftInput.Trim().ToLower() == "yes";

        IOrder order = new BasicOrder(product, price);

        // Without Gift Wrap
        Console.WriteLine($"Without Gift Wrap = Total {order.GetTotal()} Rupees");

        // With Gift Wrap if selected
        if (giftWrap)
        {
            order = new GiftWrapDecorator(order);
            Console.WriteLine($"With Gift Wrap = Total {order.GetTotal()} Rupees");
        }
    }
}
