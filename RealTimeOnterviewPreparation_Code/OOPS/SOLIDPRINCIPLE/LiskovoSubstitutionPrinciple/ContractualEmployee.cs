using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeOnterviewPreparation_Code.OOPS.SOLIDPRINCIPLE.LiskovoSubstitutionPrinciple
{
    public class ContractualEmployee : Employee
    {
        public override int CaclulateSalary()
        {
            return 200000;
        }
        public override int CaclulateBonus()
        {
            return 25000;
        }
    }
}
