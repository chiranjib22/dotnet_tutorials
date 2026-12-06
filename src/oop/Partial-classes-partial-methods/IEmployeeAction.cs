using System;
using System.Collections.Generic;
using System.Text;

namespace Partial_classes_partial_methods
{
    internal interface IEmployeeAction
    {
        void PromotionEligibilityCheck();
        bool IsEmployeeEligibleForPromotion(double salary);
    }
}
