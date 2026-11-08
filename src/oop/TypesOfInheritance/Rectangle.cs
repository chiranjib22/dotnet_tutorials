using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypesOfInheritance
{
    public class Rectangle
    {
        public double length;
        public double breadth;
        public double Area()
        {
            return length * breadth;
        }
        public double Perimeter()
        {
            return 2 * (length + breadth);
        }
    }
}
