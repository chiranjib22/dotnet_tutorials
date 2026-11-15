using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract
{
    public abstract class AbstractClassB : AbstractClassA, InterfaceClass
    {
        public override void Div(int x, int y)
        {
            throw new NotImplementedException();
        }


        //public override void Mul(int x, int y)
        //{
        //    throw new NotImplementedException();
        //}

        // if we don't implement the abstract method then the child class must be abstract
        public abstract void GCD();
        public abstract void LCM();

        // if we don't implement the interface method , the method must be abstract at this class
    }
}
