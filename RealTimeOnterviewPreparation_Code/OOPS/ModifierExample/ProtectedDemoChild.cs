using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeOnterviewPreparation_Code.OOPS.ModifierExample
{
    internal class ProtectedDemoChild
    {
        
        public void ShowMessage()
        {
            ProtectedDemoParent pDemoParent = new ProtectedDemoParent();
            pDemoParent.Display();
        }
    }
}
