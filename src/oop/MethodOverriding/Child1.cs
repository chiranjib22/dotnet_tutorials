using System;
using System.Collections.Generic;
using System.Text;

namespace MethodOverriding
{
    public class Child1 : Parent
    {
        public override void Drive() // method overriding
        {
            Console.WriteLine("Child1 drived");
            base.Drive();
        }
    }
}
