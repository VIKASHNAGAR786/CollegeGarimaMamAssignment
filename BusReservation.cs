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
        Console.WriteLine("--- Bus Reservation System ---");
        Console.Write("Enter Passenger Name: ");
        string name = Console.ReadLine() ?? "Passenger";
        Console.Write("Enter Bus Number: ");
        string busNo = Console.ReadLine() ?? "BUS001";
        Console.Write("Enter Distance (km): ");
        double.TryParse(Console.ReadLine(), out double distance);
        Console.Write("Enter Fare per km (Rs.): ");
        double.TryParse(Console.ReadLine(), out double fare);

        var ticket = new BusReservation(name, busNo, distance, fare);

        Console.WriteLine($"\n--- Booking Details ---");
        Console.WriteLine($"Passenger  : {ticket.PassengerName}");
        Console.WriteLine($"Bus Number : {ticket.BusNumber}");
        Console.WriteLine($"Distance   : {ticket.Distance} km");
        Console.WriteLine($"Fare/km    : Rs.{ticket.FarePerKm:F2}");
        Console.WriteLine($"Total Fare : Rs.{ticket.CalculateFare():F2}");
    }
}