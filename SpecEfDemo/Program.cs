using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SpecEfDemo.Data;
using SpecEfDemo.Repo;
using SpecEfDemo.Specifications;

namespace SpecEfDemo
{
    internal static class Program
    {
        private static void Main(string[] args)
        {
           using  var db = new AppDbContext();

           
                // Ensure seed data is applied for InMemory provider
                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();

                var repo = new ProductRepository(db);

                var spec = new PriceLessThanSpecification(2000);

                var cheapProducts = repo.Find(spec);

                Console.WriteLine("Products under 2000 → " + string.Join(", ", cheapProducts.Select(p => p.Name)));
            

            // Expected:
            // Products under ₹2000 → Mouse
        }
    }
}
