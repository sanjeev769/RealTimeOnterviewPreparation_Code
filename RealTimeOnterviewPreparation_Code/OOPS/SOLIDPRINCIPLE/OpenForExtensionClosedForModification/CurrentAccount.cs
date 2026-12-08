using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeOnterviewPreparation_Code.OOPS.SOLIDPRINCIPLE.OpenForExtensionClosedForModification
{
    internal class CurrentAccount : ICurrentAccount
    {
        public double CalculateInterest(int amount)
        {
            return amount + (amount * .04);
        }
    }
}
