using RealTimeOnterviewPreparation_Code.DesignPatten.StrategyPattern;
using RealTimeOnterviewPreparation_Code.DotNetExamples;
using RealTimeOnterviewPreparation_Code.OOPS;
using RealTimeOnterviewPreparation_Code.OOPS.Async;
using RealTimeOnterviewPreparation_Code.OOPS.Generics;
using RealTimeOnterviewPreparation_Code.OOPS.ModifierExample;
using RealTimeOnterviewPreparation_Code.OOPS.PartialClassDemo;
using RealTimeOnterviewPreparation_Code.OOPS.SOLIDPRINCIPLE.DependencyInversion;
using RealTimeOnterviewPreparation_Code.OOPS.SOLIDPRINCIPLE.LiskovoSubstitutionPrinciple;
using RealTimeOnterviewPreparation_Code.OOPS.SOLIDPRINCIPLE.OpenForExtensionClosedForModification;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;


namespace RealTimeOnterviewPreparation_Code
{
    internal class Program
    {
        
        static async Task Main(string[] args)
        {
            ContractualEmployee contractualEmployee = new ContractualEmployee();
            Console.WriteLine($"Contractual Employee Salary is {contractualEmployee.CaclulateSalary()} and Bonus is {contractualEmployee.CaclulateBonus()}");
            PermanentEmployee permanentEmployee = new PermanentEmployee();
            Console.WriteLine($"Permanent Employee Salary is {permanentEmployee.CaclulateSalary()} and Bonus is {permanentEmployee.CaclulateBonus()}");
            int amount = 5000;
            IAccount savingAccount = (new SavingAccount());
            IAccount currentAccountAccount = (new CurrentAccount());
            Console.WriteLine($"The actual saving amount after interest rate is {savingAccount.CalculateInterest(5000)}");
            Console.WriteLine($"The actual current amount after interest rate is {currentAccountAccount.CalculateInterest(5000)}");
            string name = "Sanjeev";
            name=name.AddName("Verma ");
            ILogger logger = new FileLogger();
            DataAccessLayer dLayer = new DataAccessLayer(logger);
            dLayer.AddCustomer("Log it as Customer DB has some problem");
            PaymentContext paymentContext = new PaymentContext(new CreditCard());
            paymentContext.MakePayment();
            string name1 = "sanjeev";
            int val1;
            ReferenceVsOut test = new ReferenceVsOut();
            test.DemonstrateRefVsOut(ref name1, out val1);
            string asyncMessage = "Async Test";
            AsyncProgrammingDemo asyncDemo = new AsyncProgrammingDemo();
            await asyncDemo.DemostartAsyncWait(asyncMessage);
            ThrowVsThrowExExample example = new ThrowVsThrowExExample();
            //example.ThrowExExample();
            //example.ThrowExample();
            ProtectedDemoChild proDemoChild = new ProtectedDemoChild();
            proDemoChild.ShowMessage();
            RealTimeOnterviewPreparation_Code.OOPS.PartialClassDemo.Employee parEmployee = new OOPS.PartialClassDemo.Employee();
            parEmployee.EmployeePart1Message();
            parEmployee.EmployeePart2Message();
            HashTableDemo hashDemo = new HashTableDemo();
            Hashtable h1Data = new Hashtable();
            h1Data= hashDemo.GetDetails();

            DictionaryDemo dicDemo = new DictionaryDemo();
            dicDemo.GetDisctionaryData();
            dicDemo.RemoveData("Name");
            dicDemo.EditData("Name");
            Console.WriteLine($"The reference variable is {name1} and out variable is {val1}");
            Console.WriteLine(name);
            Console.WriteLine("Hello, World!");
            Console.ReadLine();
        }
    }
}
