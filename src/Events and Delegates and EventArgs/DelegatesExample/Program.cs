using DelegatesExample;
using System.Reflection;

class Program
{

    static void Main(string [] args)
    {
        CallbackClass obj = new CallbackClass();
        //CallbackMethodHandler dele1 = new CallbackMethodHandler(obj.CallbackMethod);
        CallbackMethodHandler dele1 = new CallbackMethodHandler(obj.CallbackMethod);
        //CallbackClass.DoSomeWork(dele1);

        MethodInfo method = dele1.Method;
        object target = dele1.Target;
        Delegate[] InvocationList = dele1.GetInvocationList();

        Console.WriteLine($"Merge Property: {method}");
        Console.WriteLine($"Target Property: {target}");

        foreach(var item in InvocationList)
        {
            Console.WriteLine($"InvocationList: {item}");
        }

    }

}
