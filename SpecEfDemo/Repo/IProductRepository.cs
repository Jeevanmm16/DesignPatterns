using SpecEfDemo.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SpecEfDemo.Models;

namespace SpecEfDemo.Repo
{
    public interface IProductRepository
    {
        List<Product> Find(ISpecification<Product> specification);

        List<Product> GetAll();
    }
}
