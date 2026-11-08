using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
    public class BankFactory
    {
        public static IBank GetBankObject(string bankType)
        {
            if (bankType.Equals("SBI"))
            {
                return new SBI();
            }
            else if (bankType.Equals("AXIX"))
            {
                return new AXIX();
            }
            else
            {
                throw new Exception("Invalid Bank Type");
            }
        }
    }
}
