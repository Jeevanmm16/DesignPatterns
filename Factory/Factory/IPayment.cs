using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory.Factory
{
    public interface IPayment
    {
       string Pay(double amount);
    }
}
