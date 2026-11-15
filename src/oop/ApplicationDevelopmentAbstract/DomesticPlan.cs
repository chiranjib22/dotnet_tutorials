using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationDevelopmentAbstract
{
    public class DomesticPlan : Plan
    {
        protected override double GetRate()
        {
            return 2.50;
        }
    }
}
