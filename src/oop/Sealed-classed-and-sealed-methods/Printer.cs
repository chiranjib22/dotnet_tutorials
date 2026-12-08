using System;
using System.Collections.Generic;
using System.Text;

namespace Sealed_classed_and_sealed_methods
{
    public class Printer
    {
        public virtual void Display()
        {
            Console.WriteLine("Display dimensions 5X5");
        }

        public virtual void Print()
        {
            Console.WriteLine("Printer printing....");
        }
    }
}
