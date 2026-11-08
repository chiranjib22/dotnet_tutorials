// Encapsulation hides the internal state and functionality of an object that allows access through a public set of functions.
// Encapsulation means binding the data and methods togather into a single unit( class, struct, enum, interface etc).
// Implement Encapulation :
// 1. declare the class variables/ data members as private.
// 2. Provide public getter and setter methods to access the private variables or use properties to access the private variables.
// 3. Bind the data and methods together into a single unit( class, struct, enum, interface etc).

using Encapsulation;

try
{
    Bank bank = new Bank();
    bank.AccountNumber = 12345678;
    bank.Name = "Chiranjib";
    bank.Balance = 1000.0;
    double balance = bank.Balance;
    Console.WriteLine(balance);
    bank.Balance = -2000.0;
    Console.WriteLine(bank.Balance);
    bank.WithDrawAmount();
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}



