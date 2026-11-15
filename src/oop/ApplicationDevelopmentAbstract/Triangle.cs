using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationDevelopmentAbstract
{
    public class Triangle : Shape
    {
        public Triangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override double GetArea()
        {
            return (Height * Width) / 2;
        }
    }
}
