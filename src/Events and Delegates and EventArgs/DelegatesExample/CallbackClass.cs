using System;
using System.Collections.Generic;
using System.Text;

namespace DelegatesExample
{
    public delegate void CallbackMethodHandler(string message);
    public class CallbackClass
    {
        public void CallbackMethod(string message) // this is callback method because it
                                                   // is passed throw deletegate as
                                                   // a parameter of DoSomeWork()
        {
            Console.WriteLine("Callback method executed: ");
            Console.WriteLine(message);
        }

        public static void DoSomeWork(CallbackMethodHandler del)
        {
            del("Hello Delegate");
        }
    }
}
