using System;
using System.Collections.Generic;
using System.Text;

namespace MethodHiding
{
    public class Parent
    {
        public virtual void Show()
        {
            Console.WriteLine("Parent class show method");
        }

        public void Display()
        {
            Console.WriteLine("Parent class display method");
        }
    }
}
