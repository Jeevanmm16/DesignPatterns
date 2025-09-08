
using Strategy;

namespace Strategy
{
    public class RegularDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double price)
        {
            return price - (price * 0.05); // 5% discount
        }
    }
}
