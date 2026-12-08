using System;
using System.Collections.Generic;
using System.Text;

namespace ExtensionMethod
{
    public class OldClass
    {
        public int x = 100;
        public void Test1()
        {
            Console.WriteLine("Method 1 : {0}", this.x);
        }

        public void Test2()
        {
            Console.WriteLine("Method 2 : {0}", this.x);
        }
    }
}
