using UnitofWork.Data;
using UnitofWork.Service;
using UnitofWork.UnitofWork;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("=== Bank Transfer Demo with UnitOfWork (Save only) ===");

        using (var ctx = new AppDbContext())
        {
            // Reset DB for demo (drops & recreates with seed data)
            ctx.Database.EnsureDeleted();
            ctx.Database.EnsureCreated();
        }

        using (var uow = new UnitOfWork(new AppDbContext()))
        {
            var transferService = new TransferService_Uow(uow);

            PrintBalances(uow, "Initial");


            // Perform a transfer: Alice -> Bob
            transferService.Transfer_OneSave(1,  2,  100.0);

            PrintBalances(uow, "After transfer 100 (Alice -> Bob)");

            // Perform another transfer: Bob -> Alice
            transferService.Transfer_OneSave(2,  1,  50.0);

            PrintBalances(uow, "After transfer 50 (Bob -> Alice)");
        }


    }
    private static void PrintBalances(IUnitOfWork uow, string caption)
    {
        Console.WriteLine($"\n-- {caption} --");
        foreach (var acc in uow.Accounts.GetAll())
        {
            Console.WriteLine($"{acc.Name}: {acc.Balance}");
        }
        Console.WriteLine();
    }
}