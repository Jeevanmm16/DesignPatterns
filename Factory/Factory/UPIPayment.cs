using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory.Factory
{
    public class UPIPayment:IPayment
    {
       
            public string Pay(double amount)
            {
                return $"[UPIPayment] Paid {amount:0.00}";
            }
       
    }
}
