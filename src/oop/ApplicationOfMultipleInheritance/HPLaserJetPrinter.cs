using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationOfMultipleInheritance
{
    public class HPLaserJetPrinter : IPrinterTasks, IFaxTasks, IPrintDuplexTasks
    {
        public void Fax(string FaxContent)
        {
            Console.WriteLine(FaxContent);
        }

        public void Print(string PrintContent)
        {
            Console.WriteLine(PrintContent);
        }

        public void PrintDuplex(string PrintDuplexContent)
        {
            Console.WriteLine(PrintDuplexContent);
        }

        public void Scan(string ScanContent)
        {
            Console.WriteLine(ScanContent);
        }
    }
}
