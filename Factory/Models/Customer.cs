using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }          // PK
        public string Name { get; set; } = null!;
        public string? Email { get; set; }           // optional, can be unique if you want

        public List<Order> Orders { get; set; } = new();
    }
}
