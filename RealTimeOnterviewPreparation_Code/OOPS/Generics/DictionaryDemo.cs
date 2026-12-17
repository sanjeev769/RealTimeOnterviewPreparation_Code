using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeOnterviewPreparation_Code.OOPS.Generics
{
    
    public class DictionaryDemo
    {
        Dictionary<string, string> dicData = new Dictionary<string, string>();

        public Dictionary<string,string> GetDisctionaryData()
        {
            dicData.Add("Name", "Sanjeev");
            dicData.Add("Address", "Mumbai");
            dicData.Add("Education", "ABC");
            Console.WriteLine(dicData);
            return dicData;
        }

        public Dictionary<string, string> RemoveData(string key)
        {
           // Dictionary<string, string> dicCurrentData = GetDisctionaryData();
            dicData.Remove(key);
            foreach(var item in dicData)
{
                Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
            }
            return dicData;


        }

        public Dictionary<string, string> EditData(string key)
        {
            //Dictionary<string, string> dicCurrentData = GetDisctionaryData();
            dicData[key] = "Test";
            foreach (var item in dicData)
            {
                Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
            }
            return dicData;


        }
    }
}
