using System;
using System.Collections.Generic;
using System.Text;

namespace MultipleInheritance
{
    public class Vehicle : ICar, IBus   // multiple inheritance
    {
        public void Drive() // same method at both inheritance
        {
            Console.WriteLine("Car and bus drived");
        }

        void ICar.Drive()
        {
            Console.WriteLine("Car drived");
        }

        void IBus.Drive()
        {
            Console.WriteLine("Bus drived");
        }
    }
}
