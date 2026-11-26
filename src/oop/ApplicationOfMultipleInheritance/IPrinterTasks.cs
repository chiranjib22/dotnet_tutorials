using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationOfMultipleInheritance
{
    public interface IPrinterTasks
    {
        void Print(string PrintContent);   
        void Scan(string ScanContent);
    }

    interface IFaxTasks
    {
        void Fax(string FaxContent);
    }

    interface IPrintDuplexTasks
    {
        void PrintDuplex(string PrintDuplexContent);
    }
}
