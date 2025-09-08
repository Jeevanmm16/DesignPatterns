using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory.Factory
{
    internal class Crypto:IPayment
    {
       
            public string Pay(double amount)
            {
                return $"[Crypto] Paid {amount:0.00}";
            }
       
    }
}
