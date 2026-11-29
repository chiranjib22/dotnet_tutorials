using System;
using System.Collections.Generic;
using System.Text;

namespace MethodOverloading
{
    public class Methods
    {
        public void Method()
        {
            Console.WriteLine("1st Method");
        }
        //public string Method()
        //{
        //    Console.WriteLine("1st Method");
        //    return " ";
        //}

        public void Method(int i)
        {
            Console.WriteLine("2nd Method");
        }
        public void Method(string s)
        {
            Console.WriteLine("3rd Method");
        }
        public void Method(int i, string s)
        {
            Console.WriteLine("4th Method");
        }
        public void Method(string s, int i)
        {
            Console.WriteLine("5th Method");
        }
    }
}
