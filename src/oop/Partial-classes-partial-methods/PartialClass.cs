using System;
using System.Collections.Generic;
using System.Text;

namespace Partial_classes_partial_methods
{
    public partial class PartialClass
    {
        partial void PartialMethod();

        public void PublicMethod()
        {
            Console.WriteLine("This is a public method of the PartialClass.");
            PartialMethod();
        }
    }
}
