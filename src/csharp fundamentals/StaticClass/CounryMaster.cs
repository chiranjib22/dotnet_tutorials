using System;
using System.Collections.Generic;
using System.Text;

namespace StaticClass
{
    public class CounryMaster
    {
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
        public string ComputerName 
        {
            get { 
                return CommonTask.ComputerName();
            }
        }
        public void Insert()
        {
            // insert logic
        }
    }
}
