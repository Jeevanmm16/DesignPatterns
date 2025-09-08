using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repositoryy.Models;
using Repositoryy.Repo;

namespace Repositoryy.Service
{
    public class ProductService
    {
        private readonly IProductRepository repository;

        public ProductService(IProductRepository Repository)
        {
            repository = Repository;
        }
        public void GetAll()
        {
            var products=repository.GetAllProducts();
            foreach(var items in  products)
            {
               Console.WriteLine(items.ProductId+" "+items.Name+" "+items.Price);   
            }
        }
        public void GetByid(int id)
        {
            var products=repository.GetProductById(id);
            if(products == null)
            {
                Console.WriteLine($"Product with {id} Not Found");
            }
            else
            {
                Console.WriteLine(products.ProductId+" " + products.Name+" "+products.Price);
            }
        }
    }
}