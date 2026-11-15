using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationDevelopmentAbstract
{
    public class CommercialPlan : Plan
    {
        protected override double GetRate()
        {
            return 5.00;
        }
    }
}
