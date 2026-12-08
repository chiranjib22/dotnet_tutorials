using System;
using System.Collections.Generic;
using System.Text;

namespace Sealed_classed_and_sealed_methods
{
    public class Class3 : Class2
    {
        public new void Method1()
        {
            Console.WriteLine("Class3 Method1 called..");
        }
        public void Method2()
        {
            Console.WriteLine("Class3 Method2 called.");
        }
    }
}
