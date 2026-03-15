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
        var gym = new GymSubscription("Karen", 50, 12);
        Console.WriteLine($"Gym Member: {gym.MemberName}");
        Console.WriteLine($"Total Cost (discounted): ${gym.CalculateCost()}");
    }
}