using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SpecEf.Model;

namespace SpecEf.Repository
{
    internal interface IProductRepository
    {
        void AddProduct(Product product);
        void GetAllProducts();
        void CheapProducts(double price);

    }
}
