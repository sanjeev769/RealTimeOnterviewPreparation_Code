using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeOnterviewPreparation_Code.OOPS.SOLIDPRINCIPLE.OpenForExtensionClosedForModification
{
    internal interface ISavingAccount
    {
        double CalculateInterest(int amount);
    }
}
