using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratory_Activity_31
{
    internal class Program
    {
        class Account
        {
            private string Pin;
            private double Balance;
            private int FailedAttempts;
            private bool Locked;

            public Account(string pin, double initialBalance)
            {
                Pin = pin;
                Balance = initialBalance;
                FailedAttempts = 0;
                Locked = false;
            }

            public bool CheckPin(string inputPin)
            {
                if (Locked) return false;

                if (inputPin == Pin)
                {
                    FailedAttempts = 0; 
                    return true;
                }
                else
                {
                    FailedAttempts++;
                    if (FailedAttempts >= 3)
                    {
                        Locked = true;
                        Console.WriteLine("Account locked after 3 failed attempts.");
                    }
                    return false;
                }
            }
            public void Deposit(double amount)
            {
                if (amount > 0)
                {
                    Balance += amount;
                    Console.WriteLine("Deposited: " + amount);
                }
                else
                {
                    Console.WriteLine("Invalid deposit amount.");
                }
            }
            public void Withdraw(double amount)
            {
                if (amount <= 0)
                {
                    Console.WriteLine("Invalid withdrawal amount.");
                }
                else if (amount > Balance)
                {
                    Console.WriteLine("Insufficient funds.");
                }
                else
                {
                    Balance -= amount;
                    Console.WriteLine("Withdrawn: " + amount);
                }
            }

            public void ShowBalance()
            {
                Console.WriteLine("Current Balance: " + Balance);
            }

            public bool IsLocked()
            {
                return Locked;
            }
        }
        static void Main()
        {
            Account acc = new Account("1234", 1000.0);

            Console.WriteLine("Welcome to Mini ATM");
            bool loggedIn = false;

            while (!loggedIn && !acc.IsLocked())
            {
                Console.Write("Enter PIN: ");
                string input = Console.ReadLine();
                if (acc.CheckPin(input))
                {
                    loggedIn = true;
                    Console.WriteLine("Login successful!");
                }
                else if (!acc.IsLocked())
                {
                    Console.WriteLine("Wrong PIN. Try again.");
                }
            }
            if (acc.IsLocked()) return;

            while (true)
            {
                Console.WriteLine("\nATM Menu");
                Console.WriteLine("1. Check Balance");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Exit");
                Console.Write("Choose option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        acc.ShowBalance();
                        break;
                    case "2":
                        Console.Write("Enter amount to deposit: ");
                        double dep = Convert.ToDouble(Console.ReadLine());
                        acc.Deposit(dep);
                        break;
                    case "3":
                        Console.Write("Enter amount to withdraw: ");
                        double wit = Convert.ToDouble(Console.ReadLine());
                        acc.Withdraw(wit);
                        break;
                    case "4":
                        Console.WriteLine("Thank you for using Mini ATM!");
                        return;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }
}
               
