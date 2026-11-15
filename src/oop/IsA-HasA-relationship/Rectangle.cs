using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IsA_HasA_relationship
{
    public class Rectangle
    {
        public double Length;
        public double Breadth;

        public double Area()
        {
            return Length * Breadth;
        }

        public double PeriMeter()
        {
            return 2 * (Length + Breadth);
        }

    }
}
