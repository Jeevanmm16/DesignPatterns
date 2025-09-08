using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory.Factory
{
    public class PaymentFactory
    {
      

            public static IPayment Create(string method) => method.ToLower() switch
            {
                "credit" => new Creditcard(),
                "upi" => new UPIPayment(),
                "paypal" => new PayPalPayment(),
                "crypto" => new Crypto(),
                _ => throw new ArgumentException("Invalid payment method (credit/upi/paypal/crypto)")
            };
    }
 }

