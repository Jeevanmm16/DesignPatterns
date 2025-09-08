using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitOfWorkDemo.Models
{
   
        public class OrderItem
        {
            public int OrderItemId { get; set; }

            public int OrderId { get; set; }

            public Order? Order { get; set; }

            public string ProductName { get; set; } = string.Empty;

            public int Quantity { get; set; }

            public double UnitPrice { get; set; }

            public double LineTotal { get; set; }
        }
    
}
