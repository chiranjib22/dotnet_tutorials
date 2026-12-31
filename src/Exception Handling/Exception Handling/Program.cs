//try
//{
//    // exception causing and its related statement
//}
//catch(Exception ex)
//{
//    // catch the exception obj thrown by CLR
//}
//finally
//{
//    // always excuted if exception ocurred or not
//}

try
{
    int number1, number2, result;
    Console.WriteLine("Enter the number1: ");
    number1 = int.Parse(Console.ReadLine()!);
    Console.WriteLine("Enter the number2: ");
    number2 = int.Parse(Console.ReadLine()!);

    result = number1 / number2;
    Console.WriteLine($"Result is {result}");
}
catch(Exception ex) // generic catch block
{
    //Console.WriteLine(ex.Source);
    //Console.WriteLine(ex.Message);
    //Console.WriteLine(ex.HelpLink);
    Console.WriteLine(ex.StackTrace);
    Console.WriteLine("Exception occurred");
}