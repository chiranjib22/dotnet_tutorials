// Three Types of Generic Delegates         
// 1. Func Delegate
// 2. Action Delegate
// 3. Predicate Delegate

// Func Delegate : input parameters (0-16) and last parameter is out parameter which is mendatory. Must return a value.
// Action Delegate: input parameters (0-16) and no out parameter. No need to return a value.
// Predicate  Delegate: input parameter(1) and return type is bool. It is used to check a condition.

using GenericDelegate;

//AddNumberHandler addNumberHandler = new AddNumberHandler(Calculation.addNumbers);
Func<double,double,double,double> addNumberHandler = new Func<double, double, double, double>(Calculation.addNumbers);
double result = addNumberHandler.Invoke(10, 20, 30);
Console.WriteLine(result);

//AddNumber2Handler addNumber2Handler = new AddNumber2Handler(Calculation.addNumbers2);
Action<double, double, double> addNumber2Handler = new Action<double, double, double>(Calculation.addNumbers2);
addNumber2Handler.Invoke(10, 20, 30);

//CheckLengthHandler checkLengthHandler = new CheckLengthHandler(Calculation.CheckLength);
//Predicate<string> checkLengthHandler = new Predicate<string>(Calculation.CheckLength);
Predicate<string> checkLengthHandler = new Predicate<string>(x => x.Length > 5);
bool isLengthValid = checkLengthHandler.Invoke("Chiranjib");
Console.WriteLine(isLengthValid);