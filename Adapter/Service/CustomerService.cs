using Adapter.Data;
using Adapter.Data;
using Adapter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Adapter.Service
{
    public class CustomerService
    {
        public AppDbContext context;
        public CustomerService()
        {
            context = new AppDbContext();
        }

        public void Add(Customer customer)
        {
            context.Customers.Add(customer);
            context.SaveChanges();
        }

        public string GetAll()
        {
            var customers = context.Customers.ToList();

            // Serialize list to JSON string
            string json = JsonSerializer.Serialize(customers,
                new JsonSerializerOptions { WriteIndented = true });

            return json;
        }
    }

}
