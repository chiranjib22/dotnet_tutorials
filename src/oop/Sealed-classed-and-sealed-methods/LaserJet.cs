using System;
using System.Collections.Generic;
using System.Text;

namespace Sealed_classed_and_sealed_methods
{
    public class LaserJet : Printer
    {
        public sealed override void Display()
        {
            Console.WriteLine("Display Dimension 10x10");
        }

        public override void Print()
        {
            Console.WriteLine("LaserJet printer printing....");
        }
    }
}
