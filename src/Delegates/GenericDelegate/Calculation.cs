using System;
using System.Collections.Generic;
using System.Text;

namespace GenericDelegate
{
    public delegate double AddNumberHandler(double a, double b, double c);
    public delegate void AddNumber2Handler(double a, double b, double c);
    public delegate bool CheckLengthHandler(string str);
    public class Calculation
    {
        public static double addNumbers(double a, double b, double c)
        {
            return a + b + c;
        }

        public static void addNumbers2(double a, double b, double c)
        {
            Console.WriteLine(a + b + c);
        }

        public static bool CheckLength(string str)
        {
            if (str.Length > 5)
                return true;
            return false;
        }
    }
}
