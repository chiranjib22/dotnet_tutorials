
using CustomException;

try
{
    int num1 = 0, num2 = 0, result = 0;
    Console.WriteLine("Enter the first number:");
    num1 = int.Parse(Console.ReadLine()!);
    Console.WriteLine("Enter the first number:");
    num2 = int.Parse(Console.ReadLine()!);
    if (num2 % 2 != 0)
        throw new OddNumberException();

    result = num1 / num2;
    Console.WriteLine($"result : {result}");
}
catch(Exception ex)
{
    Console.WriteLine(ex.Message);
    Console.WriteLine(ex.HelpLink);
    Console.WriteLine(ex.Source);
}
finally
{
    Console.WriteLine("SomeMethod finally block");
}