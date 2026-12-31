using System;
using System.Collections.Generic;
using System.Text;

namespace MulticastDelegate
{
    public delegate void RectangleHandler(double width, double height);
    public class Rectangle
    {
        //public double Width { get; set; }
        //public double Height { get; set; }
        //public Rectangle(double width, double height)
        //{
        //    Width = width;
        //    Height = height;
        //}

        public void GetArea(double width, double height)
        {
            Console.WriteLine($"Area is {width * height}");
        }

        public void GetPerimeter(double width, double height)
        {
            Console.WriteLine($"Perimeter is {2 * (width + height)}");
        }
    }
}
