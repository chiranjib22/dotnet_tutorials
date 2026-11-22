using ApplicationDevelopmentInterface;

Console.WriteLine("Saving Account: ");
IBankServices savingAccount = new SavingAccount();
savingAccount.DepositAmount(2000);
savingAccount.DepositAmount(1000);
savingAccount.WithdrawAmount(1500);
savingAccount.WithdrawAmount(5000);
Console.WriteLine($"Saving Account Balance: {savingAccount.CheckBalance()}");

Console.WriteLine("Current Account: ");
IBankServices currentAccount = new CurrentAccount();
savingAccount.DepositAmount(500);
savingAccount.DepositAmount(1500);
savingAccount.WithdrawAmount(2600);
savingAccount.WithdrawAmount(1000);
Console.WriteLine($"Current Account Balance: {currentAccount.CheckBalance()}");