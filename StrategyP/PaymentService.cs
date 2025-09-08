using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyP
{
    public class PaymentService
    {
        private IPaymentStrategy paymentStrategy;

        public PaymentService(IPaymentStrategy paymentStrategy)
        {
            paymentStrategy = paymentStrategy;
        }

        public void SetPaymentStrategy(IPaymentStrategy strategy)
        {
            paymentStrategy = strategy;
        }

        public void MakePayment(double amount)
        {
            paymentStrategy.Pay(amount);
        }
    }

}
