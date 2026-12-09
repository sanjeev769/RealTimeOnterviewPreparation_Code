using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeOnterviewPreparation_Code.DotNetExamples
{
    public class ThrowVsThrowExExample
    {
        public void ThrowExample()
        {
            try
            {
                int x = 0;
                int y = 0;
                int z = x/y;
            }
            catch {
                throw; //Original stack trace is preserved
            }
            
        }

        public void ThrowExExample()
        {
            try
            {
                int x = 0;
                int y = 0;
                int z = x / y;
            }
            catch (Exception ex)
            {
                throw ex; //The stack trace is reset at the rethrow point, potentially losing the original throw location from the current stack trace.
            }

        }
    }
}
