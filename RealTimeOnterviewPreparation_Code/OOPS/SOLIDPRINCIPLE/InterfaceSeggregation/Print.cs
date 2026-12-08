using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeOnterviewPreparation_Code.OOPS.SOLIDPRINCIPLE.InterfaceSeggregation
{
    internal class Print : IPrint
    {
        public string PrintDocument()
        {
            return "Document Printeed Successfully";
        }
    }
}
