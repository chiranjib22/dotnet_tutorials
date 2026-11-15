using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IsA_HasA_relationship
{
    public class Cuboid : Rectangle
    {
        public double Height;
        public Cuboid(double l, double b, double h)
        {
            Length = l;
            Breadth = b;
            Height = h;
        }
        public double Volume()
        {
            return Length * Breadth * Height;
        }
    }
}
