using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeOnterviewPreparation_Code.OOPS.CommonFolderForExplanation
{
    public class ConstantAndReadOnlyDemoExample
    {
        //public const string DbConnectionStringBuilder  //Error value needs to provide during initialization.
        //public static const string number = "123"  // Error, Constants cannot be marked as static;
        public readonly string WebConnectionString = "test1";
        public const string DbConnectionStringBuilder ="test";
    }
}
