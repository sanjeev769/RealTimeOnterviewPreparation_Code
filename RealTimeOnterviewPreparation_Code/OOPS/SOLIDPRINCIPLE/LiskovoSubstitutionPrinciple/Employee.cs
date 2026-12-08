using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeOnterviewPreparation_Code.OOPS.SOLIDPRINCIPLE.LiskovoSubstitutionPrinciple
{
    public class Employee
    {
        public virtual int CaclulateSalary()
        {
            return 100000;
        }
        public virtual int CaclulateBonus()
        {
            return 50000;
        }
    }
}
