using System;

public class ParkingRecord
{
    public string VehicleNumber { get; set; }
    public DateTime EntryTime { get; set; }
    public DateTime ExitTime { get; set; }
    private const double RatePerHour = 5.0;

    public ParkingRecord(string vehicle, DateTime entry, DateTime exit)
    {
        VehicleNumber = vehicle;
        EntryTime = entry;
        ExitTime = exit;
    }

    public double CalculateFee()
    {
        double hours = (ExitTime - EntryTime).TotalHours;
        return Math.Ceiling(hours) * RatePerHour;
    }

    public static void Run()
    {
        Console.WriteLine("--- Parking Management System ---");
        Console.Write("Enter Vehicle Number: ");
        string vehicle = Console.ReadLine() ?? "UNKNOWN";
        Console.Write("Enter parking duration (hours, e.g. 2.5): ");
        double.TryParse(Console.ReadLine(), out double hours);

        DateTime entry = DateTime.Now.AddHours(-hours);
        DateTime exit = DateTime.Now;

        var p = new ParkingRecord(vehicle, entry, exit);

        Console.WriteLine($"\n--- Parking Receipt ---");
        Console.WriteLine($"Vehicle       : {p.VehicleNumber}");
        Console.WriteLine($"Entry Time    : {p.EntryTime:hh:mm tt}");
        Console.WriteLine($"Exit Time     : {p.ExitTime:hh:mm tt}");
        Console.WriteLine($"Duration      : {hours} hour(s)");
        Console.WriteLine($"Parking Fee   : Rs.{p.CalculateFee():F2} (Rs.5/hr, rounded up)");
    }
}