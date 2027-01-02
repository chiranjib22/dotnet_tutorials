using System;
using System.Collections.Generic;
using System.Text;

namespace DelegateApplication2
{
    public delegate bool EligibleToPromoted(Employee employee);

    public class Employee
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public double Experience { get; set; }
        public decimal Salary { get; set; }

        public static void PromotedEmployee(List<Employee> employees, EligibleToPromoted IsEmployeeEligible)
        {
            foreach(var employee in employees)
            {
                if(IsEmployeeEligible(employee))
                {
                    Console.WriteLine($"Employee {employee.Name} Promoted");
                }
            }
        }

        public static bool Promote(Employee employee)
        {
            if (employee.Salary > 10000)
                return true;
            return false;
        }
    }
}
