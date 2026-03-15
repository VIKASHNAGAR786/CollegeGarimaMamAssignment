using System;

public class RechargeTransaction
{
    public string MobileNumber { get; set; }
    public double RechargeAmount { get; set; }

    public RechargeTransaction(string mobile, double amount)
    {
        MobileNumber = mobile;
        RechargeAmount = amount;
    }

    public void ProcessBenefits()
    {
        Console.WriteLine($"Mobile: {MobileNumber}, Recharge: ₹{RechargeAmount}");
        if (RechargeAmount >= 1000)
            Console.WriteLine("Benefits: Bonus talktime + Extra data pack applied.");
        else if (RechargeAmount >= 500)
            Console.WriteLine("Benefits: Bonus talktime applied.");
        else
            Console.WriteLine("Benefits: None.");
    }

    public static void Run()
    {
        Console.WriteLine("--- Mobile Recharge Management System ---");
        Console.Write("Enter Mobile Number: ");
        string mobile = Console.ReadLine() ?? "0000000000";
        Console.Write("Enter Recharge Amount (Rs.): ");
        double.TryParse(Console.ReadLine(), out double amount);

        var r = new RechargeTransaction(mobile, amount);
        Console.WriteLine();
        r.ProcessBenefits();
    }
}