public abstract class PaymentCard
{
    public abstract void MakePayment(double amount);
}

public class CreditCard : PaymentCard
{
    public override void MakePayment(double amount)
    {
        Console.WriteLine($"CreditCard: Paid {amount}");
    }
}

public class GiftCard : PaymentCard
{
    private double _balance;

    public GiftCard(double balance)
    {
        _balance = balance;
    }

    public override void MakePayment(double amount)
    {
        if (amount > _balance)
        {
            throw new InvalidOperationException("Not enough balance in GiftCard!"); // ❌ unexpected
        }

        _balance -= amount;
        Console.WriteLine($"GiftCard: Paid {amount}, Remaining Balance: {_balance}");
    }
}

// Client function
public class PaymentProcessor
{
    public void ProcessPayment(PaymentCard card, double amount)
    {
        card.MakePayment(amount); // ❌ breaks if GiftCard doesn’t support all cases
    }
}

class Program
{
    static void Main()
    {
        PaymentProcessor processor = new PaymentProcessor();

        PaymentCard creditCard = new CreditCard();
        processor.ProcessPayment(creditCard, 500); // ✅ Works

        PaymentCard giftCard = new GiftCard(100);
        processor.ProcessPayment(giftCard, 200);   // ❌ Runtime failure (balance issue)
    }
}
