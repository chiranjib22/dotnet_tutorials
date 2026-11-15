using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract
{
    public class ConcreteClass : AbstractClassB
    {
        public override void Div(int x, int y)
        {
            Console.WriteLine($"Divison of {x} and {y} is : {x / y}");
        }

        public override void GCD()
        {
            Console.WriteLine($"GCD class called!");
        }

        public override void LCM()
        {
            Console.WriteLine($"LCM class called!");
        }

        public override void Mul(int x, int y)
        {
            Console.WriteLine($"Multiplication of {x} and {y} is : {x * y}");
        }
    }
}
