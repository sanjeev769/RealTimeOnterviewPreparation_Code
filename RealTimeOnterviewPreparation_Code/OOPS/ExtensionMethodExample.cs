using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeOnterviewPreparation_Code.OOPS
{
    internal static class ExtensionMethodExample
    {
        public static string AddName(this string fName, string lastName)
        {
            return fName + " " + lastName;

        }
    }
}
