using System;
using System.Collections.Generic;
using System.Text;

namespace MethodOverriding
{
    public class Developer : Employee
    {
        public override double CalculateBonus(double Salary)
        {
            double baseBonus =  base.CalculateBonus(Salary);
            double calculatedBonus = Salary * 0.20;
            Console.WriteLine($"Base Bonus: {baseBonus}, Calculated Bonus: {calculatedBonus}");
            if (calculatedBonus <= baseBonus)
            {
                return baseBonus;
            }
            return calculatedBonus;
        }   
    }
}
