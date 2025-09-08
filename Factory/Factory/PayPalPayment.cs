using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory.Factory
{
    public class PayPalPayment:IPayment
    {
       
            public string Pay(double amount)
            {
                return $"[PayPal] Paid {amount:0.00}";
            }
       
    }
}
