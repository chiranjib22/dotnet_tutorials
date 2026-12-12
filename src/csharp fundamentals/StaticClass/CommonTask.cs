using System;
using System.Collections.Generic;
using System.Text;

namespace StaticClass
{
    public static class CommonTask
    {
        public static string ComputerName()
        {
            return System.Environment.MachineName;
        }

        public static bool IsEmpty(string str)
        {
            return str.Length > 0 ? false : true;
        }
    }
}
