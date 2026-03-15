using System;

public class GymSubscription
{
    public string MemberName { get; set; }
    public double MonthlyFee { get; set; }
    public int DurationMonths { get; set; }

    public GymSubscription(string name, double fee, int months)
    {
        MemberName = name;
        MonthlyFee = fee;
        DurationMonths = months;
    }

    public double CalculateCost()
    {
        double total = MonthlyFee * DurationMonths;
        if (DurationMonths >= 12) total *= 0.8; // 20% discount for annual
        else if (DurationMonths >= 6) total *= 0.9; // 10% discount for 6 months
        return total;
    }

    public static void Run()
    {
        Console.WriteLine("--- Gym Membership Management System ---");
        Console.Write("Enter Member Name: ");
        string name = Console.ReadLine() ?? "Member";
        Console.Write("Enter Monthly Fee (Rs.): ");
        double.TryParse(Console.ReadLine(), out double fee);
        Console.Write("Enter Membership Duration (months): ");
        int.TryParse(Console.ReadLine(), out int months);

        var gym = new GymSubscription(name, fee, months);
        double cost = gym.CalculateCost();

        Console.WriteLine($"\n--- Gym Subscription ---");
        Console.WriteLine($"Member   : {gym.MemberName}");
        Console.WriteLine($"Duration : {months} month(s) x Rs.{fee:F2}/month = Rs.{fee * months:F2}");
        if (months >= 12)
            Console.WriteLine($"Discount : 20% applied (annual membership)");
        else if (months >= 6)
            Console.WriteLine($"Discount : 10% applied (6-month membership)");
        else
            Console.WriteLine($"Discount : None");
        Console.WriteLine($"Total Cost: Rs.{cost:F2}");
    }
}