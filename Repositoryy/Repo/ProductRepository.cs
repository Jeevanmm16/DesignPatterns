using Repositoryy.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repositoryy.Data;

namespace Repositoryy.Repo
{
    public class ProductRepository:IProductRepository
    {
        public AppDbContext Context;
        public ProductRepository(AppDbContext context)
        {
            Context=context;
        }

        public List<Product> GetAllProducts()
        {
            var Products = Context.Products.ToList();
            return Products;    
        }

        public Product GetProductById(int id)
        {
            var product = Context.Products.FirstOrDefault(x=>x.ProductId==id);
            return product;
        }
    }
}
