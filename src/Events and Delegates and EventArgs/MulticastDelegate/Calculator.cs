using System;
using System.Collections.Generic;
using System.Text;

namespace MulticastDelegate
{
    public delegate void CalculatorHandler(int a, int b);
    public delegate int CalculatorHandlerWithReturn(int a, int b);
    public delegate void CalculatorHandlerWithOut(out int a);
    public class Calculator
    {
        public static void Add(int x, int y)
        {
            Console.WriteLine($"Addition of {x} and {y} is : {x + y}");
        }

        public static void Sub(int x , int y)
        {
            Console.WriteLine($"Addition of {x} and {y} is : {x + y}");
        }

        public void Mul(int x, int y)
        {
            Console.WriteLine($"Multiplication of {x} and {y} is : {x * y}");
        }

        public void Div(int x, int y)
        {
            Console.WriteLine($"Divison of {x} and {y} is : {x / y}");
        }

        public int SampleCalculation(int a, int b)
        {
            return 1;
        }

        public int SampleCalculation2(int a, int b)
        {
            return 2;
        }

        public void SampleCalculationWithOut(out int a)
        {
            a = 10;
        }

        public void SampleCalculationWithOut2(out int a)
        {
            a = 20;
        }
    }
}
