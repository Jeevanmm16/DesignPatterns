using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitOfWorkDemo.Models;
using UnitOfWorkDemo.Data;

namespace UnitOfWorkDemo.Repo
{
   
        public class OrderRepository : IOrderRepository
        {
            private readonly AppDbContext _db;

            public OrderRepository(AppDbContext db)
            {
                _db = db;
            }

            public void Add(Order order)
            {
                _db.Orders.Add(order);
            }

            public Order? GetById(int id)
            {
                return _db.Orders.FirstOrDefault(o => o.OrderId == id);
            }
        }
    
}
