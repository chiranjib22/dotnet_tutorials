using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypesOfInheritance
{
    public class SmartPhone : Phone //, Camera // Multiple inheritance is not supported in c# but we can achieve it using interfaces
    {
        public void GetSmartPhoneDetails()
        {
            GetPhoneModel();
            // GetCameraDetails();
        }
    }
}
