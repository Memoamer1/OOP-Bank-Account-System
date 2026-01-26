using System;
using System.Collections.Generic;
using System.Text;

namespace BankAccount
{
    abstract internal class Account
    {
        private decimal balance;
        public string AccountNumber { get; private set; }
        protected Account(string accountNumber)
        {
            AccountNumber = accountNumber;
            balance = 0;
        }
        public decimal GetBalance()
        {
            return balance;
        }
        public void setBalance(decimal amount)
        {
            if (amount > 0)
            {
                balance = amount;
            }
        }
        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                balance += amount;
            }
        }
        public void Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
            }
        }
        public abstract decimal CalculateInterest();
        public virtual void displayinfo()
        {
            Console.WriteLine($"Account Number: {AccountNumber}");
            Console.WriteLine($"Balance: {balance}");
        }
    }
}
