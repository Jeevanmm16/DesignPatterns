using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory.Factory
{
    public class Creditcard:IPayment
    {
        public string Pay(double amount)
        {
            return $"[CreditCard] Paid {amount:0.00}";
        }
    }
}
