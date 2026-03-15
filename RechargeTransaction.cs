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
        var r1 = new RechargeTransaction("9876543210", 600);
        r1.ProcessBenefits();

        var r2 = new RechargeTransaction("1234567890", 1200);
        r2.ProcessBenefits();
    }
}