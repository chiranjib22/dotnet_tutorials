using System;
using System.Collections.Generic;
using System.Text;

namespace Sealed_classed_and_sealed_methods
{
    public class InkJet : LaserJet
    {
        public override void Print()
        {
            Console.WriteLine("InkJet printer printing....");
        }
    }
}
