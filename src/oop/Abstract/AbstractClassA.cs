using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract
{
    public abstract class AbstractClassA
    {
        public void Add(int x, int y) // concrete class
        {
            Console.WriteLine($"Addition of {x} and {y} is : {x+y}");
        }
        public void Sub(int x, int y)
        {
            Console.WriteLine($"Addition of {x} and {y} is : {x + y}");
        }

        public abstract void Mul(int x, int y); // abstract class
        public abstract void Div(int x, int y);
    }
}
