using System;

public class BusReservation
{
    public string PassengerName { get; set; }
    public string BusNumber { get; set; }
    public double Distance { get; set; }
    public double FarePerKm { get; set; }

    public BusReservation(string name, string busNo, double distance, double farePerKm)
    {
        PassengerName = name;
        BusNumber = busNo;
        Distance = distance;
        FarePerKm = farePerKm;
    }

    public double CalculateFare()
    {
        return Distance * FarePerKm;
    }

    public static void Run()
    {
        var ticket = new BusReservation("Eve", "BUS123", 150, 1.5);
        Console.WriteLine($"Passenger: {ticket.PassengerName}, Bus: {ticket.BusNumber}");
        Console.WriteLine($"Total Fare: ${ticket.CalculateFare()}");
    }
}