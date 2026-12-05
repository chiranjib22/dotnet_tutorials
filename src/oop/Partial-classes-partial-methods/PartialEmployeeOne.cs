using System;
using System.Collections.Generic;
using System.Text;

namespace Partial_classes_partial_methods
{
    public partial class PartialEmployee : IEmployeeData
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Gender { get; set; }
        public double Salary { get; set; }

        public partial bool IsEmployeeEligibleForPromotion(double salary)
        {
            if (salary > 10000)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
