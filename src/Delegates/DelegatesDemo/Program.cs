using DelegatesDemo;
using System.Reflection;

int a, b;
Operations operations = new Operations();
OperationHandler operationHandler = new OperationHandler(operations.Add);

operationHandler(10, 5);

// important properties and methods of Delegates
MethodInfo method = operationHandler.Method;
Object target = operationHandler.Target;
Delegate[] invoicationList = operationHandler.GetInvocationList();

Console.WriteLine($"Method Property : {method}");
Console.WriteLine($"Target Property : {target}");

foreach(var item in invoicationList)
{
    Console.WriteLine($"Invocation List: {item}");
}


