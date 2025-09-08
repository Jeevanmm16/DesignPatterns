using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;
using System.Linq;
using SpecEfDemo.Data;
using SpecEfDemo.Models;
using SpecEfDemo.Specifications;

namespace SpecEfDemo.Repo
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;

        public ProductRepository(AppDbContext db)
        {
            _db = db;
        }

        public List<Product> GetAll()
        {
            return _db.Products.ToList();
        }

        public List<Product> Find(ISpecification<Product> specification)
        {
            // The predicate is an Expression so EF can translate it to SQL
            return _db.Products.Where(specification.ToExpression()).ToList();
        }
    }
}

