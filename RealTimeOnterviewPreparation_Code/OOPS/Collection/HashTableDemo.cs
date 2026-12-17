using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeOnterviewPreparation_Code.OOPS.Generics
{
    public class HashTableDemo
    {
        public Hashtable GetDetails()
        {
            Hashtable hashList = new Hashtable();
            hashList.Add("1", "Sanjeev");
            hashList.Add(2, "Anil");
            return hashList;
        }
    }
}
