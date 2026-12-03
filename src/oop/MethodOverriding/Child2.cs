using System;
using System.Collections.Generic;
using System.Text;

namespace MethodOverriding
{
    public class Child2 : Child1
    {
        public override void Drive()
        {
            Console.WriteLine("Child2 drived");
            base.Drive(); // calling parent class method,
                          // only possible inside the child class, not possible outside the child class or through object of child class
        }

        // method overriding is optional, if we don't override then it will take the parent class (child1) method 
    }
}
