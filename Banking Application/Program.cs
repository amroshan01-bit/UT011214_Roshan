using System;
using System.Collections.Generic;

namespace Banking_Application
{
    class BankAccount
    {
        public string AccountHolder { get; set; }
        public int AccountNumber { get; set; }
        public decimal Balance { get; private set; }

        public List<string> Transactions = new List<string>();

        // Constructor
        public BankAccount(string holder, int number, decimal openingBalance)
        {
            AccountHolder = holder;
            AccountNumber = number;
            Balance = openingBalance;
        }

        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;

                Transactions.Add($"Deposited: {amount:f2} | Balance: {Balance:f2}");

                Console.WriteLine("Deposit Successful.");
                Console.WriteLine($"New Balance: {Balance:f2}");
            }
            else
            {
                Console.WriteLine("Invalid Amount.");
            }
        }

        public bool Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;

                Transactions.Add($"Withdrawn: {amount:f2} | Balance: {Balance:f2}");

                Console.WriteLine("Withdraw Successful.");
                Console.WriteLine($"Remaining Balance: {Balance:f2}");

                return true;
            }
            else
            {
                Console.WriteLine("Invalid Amount or Insufficient Balance.");
                return false;
            }
        }

        public void ShowTransactions()
        {
            Console.WriteLine("\n===== Transaction History =====");

            if (Transactions.Count == 0)
            {
                Console.WriteLine("No transactions yet.");
                return;
            }

            foreach (var t in Transactions)
            {
                Console.WriteLine(t);
            }
        }
    }

    internal class Program
    {
        static void WelcomeMessage()
        {
            Console.WriteLine("=================================");
            Console.WriteLine("Central Saving Bank");
            Console.WriteLine("=================================");
            Console.WriteLine("Welcome to Central Saving Bank");
            Console.WriteLine("=================================");
        }

        static void DisplayMenu()
        {
            Console.WriteLine("\n========== Main Menu ==========");
            Console.WriteLine("1. View Account");
            Console.WriteLine("2. Check Balance");
            Console.WriteLine("3. Deposit Money");
            Console.WriteLine("4. Withdraw Money");
            Console.WriteLine("5. Show Transactions");
            Console.WriteLine("6. Exit");
            Console.Write("Enter Your Choice: ");
        }

        static void DisplayAccountDetails(string bankName, BankAccount account)
        {
            Console.WriteLine("\n===== Account Details =====");
            Console.WriteLine($"Bank Name: {bankName}");
            Console.WriteLine($"Account Holder: {account.AccountHolder}");
            Console.WriteLine($"Account Number: {account.AccountNumber}");
            Console.WriteLine($"Balance: {account.Balance:f2}");
        }

        static void Main(string[] args)
        {
            WelcomeMessage();

            string bankName = "Central Saving Bank";
            int accountNumber = 22708;

            Console.Write("What is your name? ");
            string holderName = Console.ReadLine();

            Console.Write("Enter opening balance: ");

            decimal openingBalance;

            while (!decimal.TryParse(Console.ReadLine(), out openingBalance))
            {
                Console.Write("Invalid input. Enter a valid balance: ");
            }

            Console.Clear();

            // Create object using constructor
            BankAccount account = new BankAccount(
                holderName,
                accountNumber,
                openingBalance
            );

            bool running = true;

            while (running)
            {
                DisplayMenu();

                int menu;

                if (!int.TryParse(Console.ReadLine(), out menu))
                {
                    Console.WriteLine("Invalid choice.");
                    continue;
                }

                switch (menu)
                {
                    case 1:
                        DisplayAccountDetails(bankName, account);
                        break;

                    case 2:
                        Console.WriteLine($"Balance: {account.Balance:f2}");
                        break;

                    case 3:
                        Console.Write("Enter deposit amount: ");

                        if (decimal.TryParse(Console.ReadLine(), out decimal deposit))
                        {
                            account.Deposit(deposit);
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount.");
                        }

                        break;

                    case 4:
                        Console.Write("Enter withdraw amount: ");

                        if (decimal.TryParse(Console.ReadLine(), out decimal withdraw))
                        {
                            account.Withdraw(withdraw);
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount.");
                        }

                        break;

                    case 5:
                        account.ShowTransactions();
                        break;

                    case 6:
                        running = false;
                        Console.WriteLine("Thank you for using Central Saving Bank.");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}

