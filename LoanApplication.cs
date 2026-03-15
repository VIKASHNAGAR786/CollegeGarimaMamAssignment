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
        Console.WriteLine($"Applicant: {ApplicantName}");
        Console.WriteLine($"Interest: ${simpleInterest}, Total Repayment: ${total}");
    }

    public static void Run()
    {
        var loan = new LoanApplication("Ivy", 10000, 5.0, 3);
        loan.DisplayRepayment();
    }
}