namespace StrategyP
{
    public class NeftPayment : IPaymentStrategy
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Paid {amount} using NEFT");
        }
    }

}
