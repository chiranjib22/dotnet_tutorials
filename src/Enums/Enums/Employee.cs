using System;
using System.Collections.Generic;
using System.Text;

namespace Enums
{
    public class Employee
    {
        public string? Name { get; set; }
        public int Gender { get; set; }
        public static string GetGender(int gender)
        {
            switch(gender)
            {
                case (int)Genders.Unknown:
                    return "Unknown";
                case (int)Genders.Male:
                    return "Male";
                case (int)Genders.Female:
                    return "Female";
                default:
                    return "Invalid Data for Gender";
            }
        }
    }

}