using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{
    public class FestivalDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double price)
        {
            return price - (price * 0.10); // 10% discount
        }
    }
}
