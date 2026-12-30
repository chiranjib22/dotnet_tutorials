static void someMethod()
{
    try
    {
        int num1 = 0, num2 = 0, result = 0;
        Console.WriteLine("Enter the first number:");
        num1 = int.Parse(Console.ReadLine()!);
        Console.WriteLine("Enter the first number:");
        num1 = int.Parse(Console.ReadLine()!);
        result = num1 / num2;
    }
    finally
    {
        Console.WriteLine("SomeMethod finally block");
    }
}

try
{
    someMethod();
}
catch(Exception ex)
{
    Console.WriteLine("Exception Caught");
}

// List of System Exception:
// IndexOutOfRange
// Format
// NullReference
// Sql
// Arithmetic
// DividedByZero
// Overflow

