using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypesOfInheritance
{
    public class Cuboid : Rectangle
    {
        public double height;
        public Cuboid(double length, double breadth, double height)
        {
            this.length = length;
            this.breadth = breadth;
            this.height = height;
        }
        public int Volume()
        {
            return (int)(length * breadth * height);
        }
    }
}
