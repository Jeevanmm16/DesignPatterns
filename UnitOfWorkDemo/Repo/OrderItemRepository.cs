using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitOfWorkDemo.Models;
using UnitOfWorkDemo.Data;

namespace UnitOfWorkDemo.Repo
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly AppDbContext _db;

        public OrderItemRepository(AppDbContext db)
        {
            _db = db;
        }

        public void AddRange(IEnumerable<OrderItem> items)
        {
            _db.OrderItems.AddRange(items);
        }
    }
}
