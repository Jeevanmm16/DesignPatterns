using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{
    public class DiscountContext
    {
        private readonly IDiscountStrategy _strategy;

        public DiscountContext(IDiscountStrategy strategy)
        {
            _strategy = strategy;
        }

        public double GetFinalPrice(double price)
        {
            return _strategy.ApplyDiscount(price);
        }
    }

}
