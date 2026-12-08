using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeOnterviewPreparation_Code.OOPS.SOLIDPRINCIPLE.InterfaceSeggregation
{
    internal class Account : ICurrentAccount, ISavingAccount
    {
        public string openCurrentAccount()
        {
            return "Current Accoun Opened";
        }

        public string openSavingAccount()
        {
            return "Saving Account Opened";
        }
    }
}
