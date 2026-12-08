using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeOnterviewPreparation_Code.DesignPatten.StrategyPattern
{
    public class PaymentContext
    {
        public IPaymentStrategy paymentStrategy;
        public PaymentContext(IPaymentStrategy _paymentStrategy) 
        { 
            this.paymentStrategy= _paymentStrategy;
        }
        public void MakePayment()
        {
            paymentStrategy.ProcessPayment();
        }
    }
}
