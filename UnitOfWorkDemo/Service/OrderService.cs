using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitOfWorkDemo.Models;
using UnitOfWorkDemo.Repo;

namespace UnitOfWorkDemo.Service
{
    public class OrderService
    {
        private readonly IUnitOfWork _uow;

        public OrderService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public void PlaceOrder(Order order, List<OrderItem> items)
        {
            _uow.Begin();

            try
            {
                order.CreatedAt = DateTime.UtcNow;

                foreach (OrderItem it in items)
                {
                    it.LineTotal = it.Quantity * it.UnitPrice;
                }

                order.Items = items;
                order.TotalAmount = items.Sum(i => i.LineTotal);

                _uow.Orders.Add(order);
                _uow.OrderItems.AddRange(items);

                _uow.SaveChanges();
                _uow.Commit();

                Console.WriteLine("Order saved successfully with " + items.Count + " items!");
            }
            catch (Exception)
            {
                _uow.Rollback();
                throw;
            }
        }
    }
}
