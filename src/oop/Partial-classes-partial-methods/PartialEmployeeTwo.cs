using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Partial_classes_partial_methods
{
    public partial class PartialEmployee : IEmployeeAction
    {
        public void DisplayFullName()
        {
            Console.WriteLine($"Full Name is : {FirstName} {LastName}");
        }

        public void DisplayEmployeeDetails()
        {
            Console.WriteLine("Employee Details : ");
            Console.WriteLine($"First Name : {FirstName}");
            Console.WriteLine($"Last Name : {LastName}");
            Console.WriteLine($"Gender : {Gender}");
            Console.WriteLine($"Salary : {Salary}");
        }

        public partial bool IsEmployeeEligibleForPromotion(double salary);
        //{
        //    if(salary > 10000)
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}

        public void PromotionEligibilityCheck()
        {
            bool isEligible = IsEmployeeEligibleForPromotion(Salary);
            if (isEligible)
            {
                Console.WriteLine($"{FirstName} {LastName} is eligible for promotion");
            }
            else
            {
                Console.WriteLine($"{FirstName} {LastName} is not eligible for promotion");
            }
        }
    }
}
