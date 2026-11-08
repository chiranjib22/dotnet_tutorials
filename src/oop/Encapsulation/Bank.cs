using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
    public class Bank
    {
        public long AccountNumber;
        public string? Name;
        private double _Balance;
        public double Balance
        {
            get { return _Balance; }
            set
            {
                if (value > 0)
                {
                    _Balance = value;
                }
                else
                {
                    throw new Exception("Balance cannot be negative");
                }
            }
        }
        //public double GetBalance()
        //{
        //    return Balance;
        //}
        //public void SetBalance(double amount)
        //{
        //    if(amount > 0)
        //    {
        //        Balance = amount;
        //    }
        //    else
        //    {
        //        Console.WriteLine("Balance cannot be negative");

        //    }
        //}
        public void WithDrawAmount()
        {

        }
        public void Deposit()
        {

        }
    }
}
