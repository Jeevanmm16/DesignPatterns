// Base abstraction
public abstract class PaymentCard
{
    public abstract void Swipe(double amount);
}

// Interface for online payments
public interface IOnlinePayable
{
    void MakeOnlinePayment(double amount);
}

// CreditCard supports both swipe and online payments
public class CreditCard : PaymentCard, IOnlinePayable
{
    public override void Swipe(double amount)
    {
        Console.WriteLine($"CreditCard Swipe: Paid {amount}");
    }

    public void MakeOnlinePayment(double amount)
    {
        Console.WriteLine($"CreditCard Online: Paid {amount}");
    }
}

// GiftCard supports only swipe payments
public class GiftCard : PaymentCard
{
    private double _balance;

    public GiftCard(double balance)
    {
        _balance = balance;
    }

    public override void Swipe(double amount)
    {
        if (amount > _balance)
        {
            Console.WriteLine("GiftCard: Not enough balance!");
            return;
        }

        _balance -= amount;
        Console.WriteLine($"GiftCard Swipe: Paid {amount}, Remaining Balance: {_balance}");
    }
}

// Client usage
class Program
{
    static void Main()
    {
        PaymentCard giftCard = new GiftCard(100);
        giftCard.Swipe(50);   // ✅ Works fine
        giftCard.Swipe(70);   // ✅ Gracefully handled

        PaymentCard creditCard = new CreditCard();
        creditCard.Swipe(300);   // ✅ Works

        IOnlinePayable onlineCard = new CreditCard();
        onlineCard.MakeOnlinePayment(500); // ✅ Only supported by CreditCard
    }
}
