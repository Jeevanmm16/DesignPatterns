using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repositoryy.Models;

namespace Repositoryy.Repo
{
    public interface IProductRepository
    {
        List<Product> GetAllProducts();
         Product GetProductById(int id);
    }
}
