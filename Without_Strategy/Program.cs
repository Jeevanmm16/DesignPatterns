using System;

class Program
{
    static void Main(string[] args)
    {
        var service = new PaymentService();

        // UPI Payment
        service.MakePayment("UPI", 500.0);

        // NEFT Payment
        service.MakePayment("NEFT", 1000.0);

        // Card Payment
        service.MakePayment("CARD", 2000.0);

        // Unsupported
        try
        {
            service.MakePayment("WALLET", 300.0);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
