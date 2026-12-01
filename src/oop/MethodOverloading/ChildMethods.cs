using System;
using System.Collections.Generic;
using System.Text;

namespace MethodOverloading
{
    public class ChildMethods : Methods
    {
        public void Method(string a, string b)
        {
            Console.WriteLine("child overloaded method called!");
        }
    }
}
