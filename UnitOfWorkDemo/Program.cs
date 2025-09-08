using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using UnitOfWorkDemo.Models;
using UnitOfWorkDemo.Repo;
using UnitOfWorkDemo.Data;
using UnitOfWorkDemo.Service;

namespace UowDemo
{
    internal static class Program
    {
        private static void Main(string[] args)
        {
            var db = new AppDbContext();



                var orderRepo = new OrderRepository(db);
                var itemRepo = new OrderItemRepository(db);

                using (var uow = new UnitOfWork(db, orderRepo, itemRepo))
                {
                    var svc = new OrderService(uow);

                    var order = new Order
                    {
                        CustomerName = "Ganesh"
                    };

                    var items = new List<OrderItem>
                    {
                        new OrderItem { ProductName = "Mouse", Quantity = 1, UnitPrice = 1200 },
                        new OrderItem { Quantity = 1, UnitPrice = 2500 }
                    };

                    svc.PlaceOrder(order, items);
                }
            

            // Expected output:
            // Order saved successfully with 2 items!
        }
    }
}
