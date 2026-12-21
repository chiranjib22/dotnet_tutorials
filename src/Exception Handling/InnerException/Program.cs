using System.Text;

try
{
    try
    {
        int number1, number2, result;

        Console.WriteLine("Enter the first Number: ");
        number1 = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Enter the second Number: ");
        number2 = int.Parse(Console.ReadLine()!);

        if (number2 == 0)
            throw new DivideByZeroException();

        result = number1 / number2;
        Console.WriteLine($"Result is :{result}");
    }
    catch (Exception ex)
    {
        //Console.WriteLine("Inner exception:");
        //Console.WriteLine(ex.Message);

        string filePath = @"D:\Projects\LogFile\Log.txt";
        if (File.Exists(filePath))
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append($"Message : {ex.Message}");
            stringBuilder.Append($"GetType() : {ex.GetType()}");
            stringBuilder.Append($"GetType().Name : {ex.GetType().Name}");

            using (StreamWriter streamWriter = new StreamWriter(filePath))
            {
                streamWriter.Write(stringBuilder.ToString());
            }
            Console.WriteLine("There is a problem!Please try Later!");

        }
        else
        {
            string Message = filePath + " Does Not Exist";
            throw new FileNotFoundException(Message, ex); // here the inner exception is dividedByZeroException
        }
    }
}
catch (Exception ex2)
{
    Console.WriteLine("Outer Exception:");
    Console.WriteLine(ex2.Message);

    if(ex2.InnerException is not null)
    {
        Console.WriteLine("Inner Exception:");
        Console.WriteLine(ex2.InnerException.Message);
    }
}
