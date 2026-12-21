using System;
using System.Collections.Generic;
using System.Text;

namespace CustomException
{
    public class OddNumberException : Exception
    {
        public override string Message
        {
            get
            {
                return "Divisor cannot be odd number";
            }
        }

        public override string HelpLink
        {
            get
            {
                return "Get More Information from here: " +
                    "https://dotnettutorials.net/lesson/create-custom-exception-csharp/";
            }
        }
    }
}
