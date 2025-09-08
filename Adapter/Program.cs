using System;
using Adapter.Data;
using Adapter.Models;
using Adapter.Service;

internal class Program
{
    private static void Main(string[] args)
    {
        // 1) Ensure database exists
        using (var db = new AppDbContext())
        {
            db.Database.EnsureCreated();
        }

        // 2) Wire legacy JSON service + HTML adapter
        var service = new CustomerService();                              // returns JSON
        ICustomerHtmlService html = new JsonToHtmlCustomerAdapter(service); // JSON -> HTML

        // 3) Menu
        while (true)
        {
            Console.WriteLine("\n=== Customer Console (Adapter over Legacy JSON) ===");
            Console.WriteLine("1) List all customers (HTML)");
            Console.WriteLine("2) Add customer (Name, Age)");
            Console.WriteLine("3) Show legacy JSON (raw)");
            Console.WriteLine("0) Exit");
            Console.Write("Choose: ");
            var choice = (Console.ReadLine() ?? "").Trim();

            switch (choice)
            {
                case "1":
                    Console.WriteLine(html.ListCustomersHtml());
                    Pause();
                    break;

                case "2":
                    AddFlow(service, html);
                    Pause();
                    break;

                case "3":
                    Console.WriteLine(service.GetAll()); // raw JSON from legacy service
                    Pause();
                    break;

                case "0":
                    if (service is IDisposable d) d.Dispose();
                    return;

                default:
                    Console.WriteLine("Unknown option.");
                    break;
            }
        }
    }

    private static void AddFlow(CustomerService service, ICustomerHtmlService html)
    {
        Console.Write("Name: ");
        var name = (Console.ReadLine() ?? "").Trim();

        Console.Write("Age: ");
        var ageStr = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Name is required.");
            return;
        }

        if (!int.TryParse(ageStr, out var age) || age < 0 || age > 130)
        {
            Console.WriteLine("Age must be a number between 0 and 130.");
            return;
        }

        // Persist via legacy service
        service.Add(new Customer { Name = name, CustomerAge = age });

        // Show updated list (HTML via adapter)
        Console.WriteLine("\nAdded! Current customers (HTML):");
        Console.WriteLine(html.ListCustomersHtml());
    }

    private static void Pause()
    {
        Console.WriteLine("\nPress ENTER to continue...");
        Console.ReadLine();
    }
}
