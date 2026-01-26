using System;
using BankAccount;

class Program
{
    static void Main()
    {
        Account acc1 = new SavingsAccount("SA-1001", 10000, 0.05m);
        Account acc2 = new CurrentAccount("CA-2001", 5000, 100);

        acc1.Deposit(2000);
        acc2.Withdraw(500);

        acc1.displayinfo();
        Console.WriteLine("------------------");
        acc2.displayinfo();

        Console.WriteLine("------------------");
        Console.WriteLine("Polymorphism Test:");
        Console.WriteLine($"Interest for acc1: {acc1.CalculateInterest()}");
        Console.WriteLine($"Interest for acc2: {acc2.CalculateInterest()}");

    }
}