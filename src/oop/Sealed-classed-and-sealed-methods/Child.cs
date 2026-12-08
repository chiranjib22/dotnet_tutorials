using System;
using System.Collections.Generic;
using System.Text;

namespace Sealed_classed_and_sealed_methods
{
    public class Child : Parent
    {
        public sealed override void Show()
        {
            Console.WriteLine("Child class show method");
        }
    }
}
