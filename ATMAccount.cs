using System;
using System.Collections.Generic;

public class ATMAccount
{
    private string accountNumber;
    private string customerName;
    private int pin;
    private double balance;
    private List<string> history;

    public ATMAccount(string accNo, string name, int pin, double initialBalance)
    {
        accountNumber = accNo;
        customerName = name;
        this.pin = pin;
        balance = initialBalance;
        
        history = new List<string>();
        history.Add($"Account created. Initial Balance: ${balance}");
    }

    public void Deposit(double amount)
    {
        balance += amount;
        history.Add($"Deposited: ${amount}. New Balance: ${balance}");
        Console.WriteLine($"Deposited ${amount} successfully.");
    }

    public void Withdraw(double amount)
    {
        if (amount > balance)
        {
            Console.WriteLine("Insufficient funds!");
            return;
        }

        balance -= amount;
        history.Add($"Withdrew: ${amount}. New Balance: ${balance}");
        Console.WriteLine($"Withdrew ${amount} successfully.");
    }

    public void BalanceInquiry()
    {
        Console.WriteLine($"Current Balance for {customerName} (Acct: {accountNumber}): ${balance}");
    }

    public void MiniStatement()
    {
        Console.WriteLine("\n--- Mini Statement ---");
        foreach (var transaction in history)
        {
            Console.WriteLine(transaction);
        }
        Console.WriteLine("----------------------");
    }

    public static void Run()
    {
        // Initialize an account for the simulation
        ATMAccount atm = new ATMAccount("987654321", "John Doe", 1234, 1000.00);

        Console.WriteLine("--- Welcome to the ATM Banking Simulator ---");
        Console.Write("Please enter your PIN (Hint: 1234): ");
        
        if (!int.TryParse(Console.ReadLine(), out int inputPin) || inputPin != atm.pin)
        {
            Console.WriteLine("Invalid PIN. Access Denied.");
            return; // Goes back to the main menu
        }

        while (true)
        {
            Console.WriteLine("\n[ ATM MENU ]");
            Console.WriteLine("1. Balance Inquiry");
            Console.WriteLine("2. Deposit Money");
            Console.WriteLine("3. Withdraw Money");
            Console.WriteLine("4. Mini Statement");
            Console.WriteLine("0. Exit ATM");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    atm.BalanceInquiry();
                    break;
                case "2":
                    Console.Write("Enter amount to deposit: $");
                    if (double.TryParse(Console.ReadLine(), out double depAmount) && depAmount > 0)
                        atm.Deposit(depAmount);
                    else
                        Console.WriteLine("Invalid amount entered.");
                    break;
                case "3":
                    Console.Write("Enter amount to withdraw: $");
                    if (double.TryParse(Console.ReadLine(), out double withAmount) && withAmount > 0)
                        atm.Withdraw(withAmount);
                    else
                        Console.WriteLine("Invalid amount entered.");
                    break;
                case "4":
                    atm.MiniStatement();
                    break;
                case "0":
                    Console.WriteLine("Thank you for using our ATM. Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }
}