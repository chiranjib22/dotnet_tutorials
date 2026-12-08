using System;
using System.Collections.Generic;
using System.Text;

namespace Sealed_classed_and_sealed_methods
{
    public class GrandChild : Child 
    {
        public new void Show()
        {
            Console.WriteLine("GrandChild class show method");
        }   
    }
}
