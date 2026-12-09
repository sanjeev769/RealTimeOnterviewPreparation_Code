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
                throw;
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
                throw ex;
            }

        }
    }
}
