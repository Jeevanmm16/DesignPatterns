using StrategyP;
using System;

class Program
{
    static void Main(string[] args)
    {
        var service = new PaymentService(new UpiPayment());
        service.MakePayment(500.0);   // Paid 500 using UPI

        service.SetPaymentStrategy(new NeftPayment());
        service.MakePayment(1000.0);  // Paid 1000 using NEFT

        service.SetPaymentStrategy(new CreditCardPayment());
        service.MakePayment(2000.0);  // Paid 2000 using Credit Card
    }
}
