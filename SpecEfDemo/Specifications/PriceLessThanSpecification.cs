using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Linq.Expressions;
using SpecEfDemo.Models;

namespace SpecEfDemo.Specifications
{
    public class PriceLessThanSpecification : ISpecification<Product>
    {
        private readonly double _threshold;

        public PriceLessThanSpecification(double threshold)
        {
            _threshold = threshold;
        }

        public Expression<Func<Product, bool>> ToExpression()
        {
            return p => p.Price < _threshold;
        }
    }
}

