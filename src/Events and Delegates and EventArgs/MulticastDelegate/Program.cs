using MulticastDelegate;

//Rectangle rectangle = new Rectangle();

//RectangleHandler rectangleHandler = new RectangleHandler(rectangle.GetArea);

//// append new method
//rectangleHandler += rectangle.GetPerimeter;
//Delegate[] InvocationList = rectangleHandler.GetInvocationList();

//Console.WriteLine("InvocationList: ");
//foreach(var item in InvocationList)
//{
//    Console.WriteLine(item);
//}
//rectangleHandler(25.0, 25.0);

//// remove new method
//rectangleHandler -= rectangle.GetArea;

//rectangleHandler(25.0, 25.0);

Calculator calculator = new Calculator();
CalculatorHandler del1 = new CalculatorHandler(Calculator.Add);
CalculatorHandler del2 = new CalculatorHandler(Calculator.Sub);
CalculatorHandler del3 = new CalculatorHandler(calculator.Div);
CalculatorHandler del4 = new CalculatorHandler(calculator.Mul);

// another way to creating multicast delegates
CalculatorHandler del5 = del1 + del2 + del3 + del4 ;

Delegate[] InvocationList = del5.GetInvocationList();
Console.WriteLine("InvocationList:");
foreach(var item in InvocationList)
{
    Console.WriteLine($"{item}");
}
Console.WriteLine("Invoking Multicast Delegate:: ");
del5.Invoke(20, 5); // multicast delegate call

Console.WriteLine("Invoking Single Delegate:: ");
del4.Invoke(20, 5); // singlecast delegate call

del5 -= del4;

Console.WriteLine("Invoking Multicast Delegate:: ");
del5.Invoke(20, 5); // multicast delegate call

CalculatorHandlerWithReturn del6 = new CalculatorHandlerWithReturn(calculator.SampleCalculation);
del6 += calculator.SampleCalculation2;

int value = del6.Invoke(20, 5);
Console.WriteLine($"value : {value}");
Console.WriteLine($"value : {value}");

CalculatorHandlerWithOut del7 = new CalculatorHandlerWithOut(calculator.SampleCalculationWithOut);





