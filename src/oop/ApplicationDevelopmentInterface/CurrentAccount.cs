using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationDevelopmentInterface
{
    public class CurrentAccount : IBankServices
    {
        private decimal Balance = 0;
        public decimal CheckBalance()
        {
            return Balance;
        }

        public bool DepositAmount(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid amount for deposit");
                return false;
            }
            else
            {
                Balance += amount;
                Console.WriteLine($"You have Deposited: {amount}");
                Console.WriteLine($"Your account balance: {Balance}");
                return true;
            }
        }

        public bool WithdrawAmount(decimal amount)
        {
            if (Balance < amount)
            {
                Console.WriteLine("You have Insufficient balance!");
                return false;
            }
            else
            {
                Balance -= amount;
                Console.WriteLine($"You have Successfully Withdraw: {amount}");
                Console.WriteLine($"Your Account Balance: {Balance}");
                return true;
            }
        }
    }
}
