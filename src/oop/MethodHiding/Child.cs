using System;
using System.Collections.Generic;
using System.Text;

namespace MethodHiding
{
    public class Child : Parent
    {
        // Method overriding
        public override void Show()
        {
            Parent parent = new Parent();
            parent.Show(); // Call the base class method. Approach 1
            base.Display(); // Call the base class method . Approach 2
            Console.WriteLine("Child class show method");
        }

        // Method hiding
        public new void Display()
        {
            Console.WriteLine("Child class display method");
        }
    }
}
