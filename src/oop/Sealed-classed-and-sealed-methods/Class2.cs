using System;
using System.Collections.Generic;
using System.Text;

namespace Sealed_classed_and_sealed_methods
{
    public class Class2 : Class1
    {
        private void Method2()
        {
            Console.WriteLine("Class2 Private Method2");
        }

        public sealed override void Method1()
        {
            Console.WriteLine("Class 2 Sealed Method1");
        }
    }
}
