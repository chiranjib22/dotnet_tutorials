using System;
using System.Collections.Generic;
using System.Text;

namespace MethodOverloading
{
    public class ConstructorOverloading
    {
        int x, y, z;
        public ConstructorOverloading(int x)
        {
            Console.WriteLine("Constructor1 Called");
            this.x = 10;
        }

        public ConstructorOverloading(int x, int y)
        {
            Console.WriteLine("Constructor1 Called");
            this.x = x;
            this.y = y;
        }

        public ConstructorOverloading(int x, int y, int z)
        {
            Console.WriteLine("Constructor1 Called");
            this.x = x;
            this.y = y;
            this.z = z;
        }
    }
}
