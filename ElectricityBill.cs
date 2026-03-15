using System;

public class ElectricityBill
{
    public string ConsumerId { get; set; }
    public int UnitsConsumed { get; set; }

    public ElectricityBill(string id, int units)
    {
        ConsumerId = id;
        UnitsConsumed = units;
    }

    public double CalculateBill()
    {
        if (UnitsConsumed <= 100) return UnitsConsumed * 1.5;
        if (UnitsConsumed <= 300) return (100 * 1.5) + ((UnitsConsumed - 100) * 2.0);
        return (100 * 1.5) + (200 * 2.0) + ((UnitsConsumed - 300) * 3.0);
    }

    public static void Run()
    {
        var bill = new ElectricityBill("ELEC123", 250);
        Console.WriteLine($"Consumer ID: {bill.ConsumerId}");
        Console.WriteLine($"Total Electricity Bill (250 units): ${bill.CalculateBill()}");
    }
}