using System;
using System.Collections.Generic;
using System.Text;

namespace MethodHiding
{
    public class Child : Parent
    {
        // Merhod overriding
        public override void Show()
        {
            Console.WriteLine("Child class show method");
        }

        // Method hiding
        public new void Display()
        {
            Console.WriteLine("Child class display method");
        }
    }
}
