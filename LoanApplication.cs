using System;

public class LoanApplication
{
    public string ApplicantName { get; set; }
    public double LoanAmount { get; set; }
    public double InterestRate { get; set; }
    public int LoanDurationYears { get; set; }

    public LoanApplication(string name, double amount, double rate, int years)
    {
        ApplicantName = name;
        LoanAmount = amount;
        InterestRate = rate;
        LoanDurationYears = years;
    }

    public void DisplayRepayment()
    {
        double simpleInterest = (LoanAmount * InterestRate * LoanDurationYears) / 100;
        double total = LoanAmount + simpleInterest;
        Console.WriteLine($"\n--- Loan Details ---");
        Console.WriteLine($"Applicant       : {ApplicantName}");
        Console.WriteLine($"Loan Amount     : Rs.{LoanAmount:F2}");
        Console.WriteLine($"Interest Rate   : {InterestRate}% per annum");
        Console.WriteLine($"Duration        : {LoanDurationYears} year(s)");
        Console.WriteLine($"Total Interest  : Rs.{simpleInterest:F2}");
        Console.WriteLine($"Total Repayment : Rs.{total:F2}");
    }

    public static void Run()
    {
        Console.WriteLine("--- Loan Management System ---");
        Console.Write("Enter Applicant Name: ");
        string name = Console.ReadLine() ?? "Applicant";
        Console.Write("Enter Loan Amount (Rs.): ");
        double.TryParse(Console.ReadLine(), out double amount);
        Console.Write("Enter Annual Interest Rate (%): ");
        double.TryParse(Console.ReadLine(), out double rate);
        Console.Write("Enter Loan Duration (Years): ");
        int.TryParse(Console.ReadLine(), out int years);

        var loan = new LoanApplication(name, amount, rate, years);
        loan.DisplayRepayment();
    }
}