using Factory.Services;
using Factory.Models;


internal class Program
{
    private static void Main(string[] args)
    {
        OrderService order=new OrderService();

        Console.WriteLine("Enter customerid if exists");
        Console.Write("Enter Customer Id (int): ");
        int custId = int.Parse(Console.ReadLine()!);

        Console.Write("If this customer doesn't exist, enter a name to create: ");
        string? custNameIfNew = Console.ReadLine();

        Console.Write("Enter Amount: ");
        double amount = double.Parse(Console.ReadLine()!);

        Console.Write("Payment method (credit/upi/paypal/crypto): ");
        string method = Console.ReadLine()!;

        order.placeOrder(custId,custNameIfNew,amount,method);

    }
}