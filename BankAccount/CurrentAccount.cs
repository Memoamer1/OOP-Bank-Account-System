using System;
using System.Collections.Generic;
using System.Text;

namespace BankAccount
{
    internal class CurrentAccount: Account
    {
        private decimal monthlyFee;

        public CurrentAccount(string accountNumber, decimal monthlyFee, int v) 
            : base(accountNumber)
        {
            this.monthlyFee = monthlyFee;
        }
        public override decimal CalculateInterest()
        {
            return 0; // Current accounts do not earn interest
        }
        public void DeductMonthlyFee()
        {
            Withdraw(monthlyFee);
        }
        public override void displayinfo()
        {
            Console.WriteLine("Current Account Info:");
            base.displayinfo();
            Console.WriteLine($"Monthly Fee: {monthlyFee}");
            Console.WriteLine($"Calculated Interest: {CalculateInterest()}");
        }
    }
}
