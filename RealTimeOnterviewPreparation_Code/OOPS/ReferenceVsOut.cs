using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeOnterviewPreparation_Code.OOPS
{
    public class ReferenceVsOut
    {
        public void DemonstrateRefVsOut(ref string fName, out int value1)
        {
            fName = "Sanjeev Verma";
            value1 = 23;
        }
    }
}
