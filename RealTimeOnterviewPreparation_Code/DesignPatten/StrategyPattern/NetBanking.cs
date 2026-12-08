using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeOnterviewPreparation_Code.DesignPatten.StrategyPattern
{
    internal class NetBanking : IPaymentStrategy
    {
        public void ProcessPayment()
        {
            Console.WriteLine("Payment Through Netbanking");
        }
    }
}
