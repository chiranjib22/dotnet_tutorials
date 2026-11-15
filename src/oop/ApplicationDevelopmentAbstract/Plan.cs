using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationDevelopmentAbstract
{
    public abstract class Plan
    {
        protected abstract double GetRate();
        public void Calculation(int units)
        {
            double rate = GetRate();
            Console.WriteLine($"Bill amount for {units} Units is: {rate * units} TK BDT");
        }
    }
}
