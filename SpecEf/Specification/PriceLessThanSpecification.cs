using SpecEf.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SpecEf.Specification
{
    internal class PriceLessThanSpecification : IPriceless<Product>
    {
        public Expression<Func<Product, bool>> IsPriceless(double price)
        {
            return p => p.Price < price;
        }
    }
}
