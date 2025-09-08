using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId {  get; set; }

        public double Amount { get; set; }

        public string PaymentMethod { get; set; } = null!;

        public Customer? Customer { get; set; }

    }
}
