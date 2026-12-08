using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace RealTimeOnterviewPreparation_Code.OOPS.Async
{
    public class AsyncProgrammingDemo
    {
        public async Task DemostartAsyncWait(string message)
        {
            await Task.Delay(1000);
            Console.WriteLine($"{message}");
        }
    }
}
