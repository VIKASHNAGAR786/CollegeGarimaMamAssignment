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
        var p = new ParkingRecord("AB-1234", DateTime.Now.AddHours(-3.5), DateTime.Now);
        Console.WriteLine($"Vehicle: {p.VehicleNumber}, Total Parking Fee: ${p.CalculateFee()}");
    }
}