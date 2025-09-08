public class PaymentService
{
    public void MakePayment(string method, double amount)
    {
        if (method == "UPI")
        {
            Console.WriteLine($"Paid {amount} using UPI");
        }
        else if (method == "NEFT")
        {
            Console.WriteLine($"Paid {amount} using NEFT");
        }
        else if (method == "CARD")
        {
            Console.WriteLine($"Paid {amount} using Credit Card");
        }
        else
        {
            throw new NotSupportedException("Payment method not supported");
        }
    }
}
