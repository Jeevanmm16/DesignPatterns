using Without_Unit.Data;
using Without_Unit.Repository;
using Without_Unit.Model;
using Without_Unit.Service;
 internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("=== No Unit of Work demo (partial commit risk) ===");
        using var context = new AppDbContext();
        context.Database.EnsureCreated();
        context.Database.EnsureCreated();

        var repo = new AccountRepository(context);
        var service = new TransferService(repo);

        Console.WriteLine("Initial Balances");

        service.AllData();
        try
        {
            Console.WriteLine("Attempting transfer 100 (Alice -> Bob) with forced failure AFTER debit...");
            service.Transfer(fromId: 1, toId: 2, amount: 100.0, forceFailAfterDebit: true);
        }
        catch (Exception ex)
        {
            Console.WriteLine("[NoUoW] ERROR: " + ex.Message);
        }
        Console.WriteLine("After Transfer Balances");

        service.AllData();

    }
}