using System;
using System.Collections.Generic;
using System.Text;

namespace DelegatesDemo
{
    public delegate void OperationHandler(int a, int b);
    public class Operations
    {
        public void Add(int a,int b)
        {
            Console.WriteLine(a + b);
        }
    }
}
