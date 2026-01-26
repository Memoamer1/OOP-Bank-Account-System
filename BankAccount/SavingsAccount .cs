using System;
using System.Collections.Generic;
using System.Text;

namespace BankAccount
{
    internal class SavingsAccount: Account
    {
        private decimal interestRate;
        public SavingsAccount(string accountNumber, decimal interestRate, decimal v) 
            : base(accountNumber)
        {
            this.interestRate = interestRate;
        }
        public override decimal CalculateInterest()
        {
            return GetBalance() * interestRate;
        }
        public override void displayinfo()
        {
            Console.WriteLine("Savings Account Info:");
            base.displayinfo();
            Console.WriteLine($"Interest Rate: {interestRate}");
            Console.WriteLine($"Calculated Interest: {CalculateInterest()}");
        }

    }
}
