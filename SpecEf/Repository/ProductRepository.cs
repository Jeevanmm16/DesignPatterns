using SpecEf.Data;
using SpecEf.Model;
using SpecEf.Specification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpecEf.Repository
{
    internal class ProductRepository : IProductRepository
    {
        public AppDbContext Context;

      
             
        public ProductRepository(AppDbContext context)
        {
            Context = context;
        }
        
        public void AddProduct(Product product)
        {
           Context.items.Add(product);  
            Context.SaveChanges();
        }

        public void CheapProducts(double price)
        {
            var check=new PriceLessThanSpecification();
            var result=Context.items.Where(check.IsPriceless(price)).ToList();
            if(result.Count==0)
            {
                Console.WriteLine("No cheap products found.");
                return;
            }
            foreach (var p in result)
            {
                Console.WriteLine($"{p.Name} is cheap product.");
            }

        }

        public void GetAllProducts()
        {
           var products= Context.items.ToList();
            foreach(var items in products)
            {
                Console.WriteLine(items.ProductId + " " + items.Name + " " + items.Price);
            }
        }
    }
}
