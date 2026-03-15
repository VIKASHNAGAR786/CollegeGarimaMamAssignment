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
        Console.WriteLine("--- Electricity Billing System ---");
        Console.Write("Enter Consumer ID: ");
        string id = Console.ReadLine() ?? "CONS001";
        Console.Write("Enter Units Consumed: ");
        int.TryParse(Console.ReadLine(), out int units);

        var bill = new ElectricityBill(id, units);

        Console.WriteLine($"\n--- Electricity Bill ---");
        Console.WriteLine($"Consumer ID     : {bill.ConsumerId}");
        Console.WriteLine($"Units Consumed  : {bill.UnitsConsumed}");
        Console.WriteLine($"Slab Rates      : 0-100 units @ Rs.1.5, 101-300 @ Rs.2.0, >300 @ Rs.3.0");
        Console.WriteLine($"Total Bill      : Rs.{bill.CalculateBill():F2}");
    }
}