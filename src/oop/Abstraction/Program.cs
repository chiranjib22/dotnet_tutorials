using Abstraction;

// Abstraction is a process of hiding the implementation details and showing only functionality to the user.
// Implement Abstraction :
// 1. Use abstract class and abstract methods.
// 2. Use interface and implement the interface in the class.
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Transaction doing SBI Bank");
        SBI sbi = new SBI();
        sbi.ValidateCard();
        sbi.WithdrawMoney();
        sbi.CheckBalanace();
        sbi.BankTransfer();
        sbi.MiniStatement();

        Console.WriteLine("\nTransaction doing AXIX Bank");
        AXIX AXIX = new AXIX();
        AXIX.ValidateCard();
        AXIX.WithdrawMoney();
        AXIX.CheckBalanace();
        AXIX.BankTransfer();
        AXIX.MiniStatement();
    }
}