using System.Collections.Generic;
using System.Reflection.Emit;
using Unitofwork_Assesment.Data;
using Unitofwork_Assesment.Models;


internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Existing Seeded Data:");
        ViewSeededData();

        Console.WriteLine("\nChoose an option:");
        Console.WriteLine("1. Place Valid Order (with valid products)");
        Console.WriteLine("2. Place Invalid Order (with non-existing product)");

        var choice = Console.ReadLine();

        if (choice == "1")
            PlaceValidOrder();
        else if (choice == "2")
            PlaceInvalidOrder();
        else
            Console.WriteLine("Invalid choice!");

        Console.WriteLine("\nFinal Data After Operation:");
        ViewSeededData();
    }

    // Valid Case: Order + Items saved together in one SaveChanges()
    static void PlaceValidOrder()
    {
        Console.WriteLine("\nPlacing a VALID Order: CustomerId=200 with real products (1 and 2).");

        using var context = new AppDbContext();

        try
        {
            var order = new Order { CustomerId = 200, OrderDate = DateTime.Now };

            var orderItems = new List<OrderItem>
        {
            new OrderItem { Order = order, ProductId = 1, Quantity = 1 },
            new OrderItem { Order = order, ProductId = 2, Quantity = 2 }
        };

            context.Orders.Add(order);
            context.OrderItems.AddRange(orderItems);

            context.SaveChanges();

            Console.WriteLine("Order placed successfully. Both order and items committed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to place valid order. Nothing saved.");
            Console.WriteLine("Reason: " + ex.Message);
        }
    }

    // Invalid Case: Bad ProductId will rollback entire SaveChanges()
    static void PlaceInvalidOrder()
    {
        Console.WriteLine("\nPlacing an INVALID Order: CustomerId=300 with one valid ProductId=1 and one invalid ProductId=9999.");

        using var context = new AppDbContext();

        try
        {
            var order = new Order { CustomerId = 300, OrderDate = DateTime.Now };

            var orderItems = new List<OrderItem>
       {
        new OrderItem { Order = order, ProductId = 1, Quantity = 1 },    // valid product
        new OrderItem { Order = order, ProductId = 9999, Quantity = 1 } // invalid product
        };

            context.Orders.Add(order);
            context.OrderItems.AddRange(orderItems);

            context.SaveChanges();

            Console.WriteLine("This line should not execute!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to place invalid order. Nothing saved to DB.");
            Console.WriteLine("Reason: " + ex.Message);
        }
    }


    // Show Seeded Data
    static void ViewSeededData()
    {
        using var context = new AppDbContext();
        var products = context.Products;
        var orders = context.Orders;
        var items = context.OrderItems;

        Console.WriteLine("\nProducts:");
        foreach (var p in products)
            Console.WriteLine($"{p.Id}: {p.Name} - {p.Price}");

        Console.WriteLine("\nOrders:");
        foreach (var o in orders)
            Console.WriteLine($"{o.Id}: Customer {o.CustomerId}, Date {o.OrderDate}");

        Console.WriteLine("\nOrder Items:");
        foreach (var oi in items)
            Console.WriteLine($"Order {oi.OrderId}: Product {oi.ProductId}, Qty {oi.Quantity}");
    }


}

