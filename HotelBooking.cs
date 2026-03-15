using System;

public class HotelBooking
{
    public string GuestName { get; set; }
    public int RoomNumber { get; set; }
    public string RoomType { get; set; }
    public int NumberOfNights { get; set; }
    public double CostPerNight { get; set; }

    public HotelBooking(string guest, int room, string type, int nights, double cost)
    {
        GuestName = guest;
        RoomNumber = room;
        RoomType = type;
        NumberOfNights = nights;
        CostPerNight = cost;
    }

    public double CalculateFinalCharges(double additionalServices)
    {
        return (NumberOfNights * CostPerNight) + additionalServices;
    }

    public static void Run()
    {
        Console.WriteLine("--- Hotel Room Booking System ---");
        Console.Write("Enter Guest Name: ");
        string guest = Console.ReadLine() ?? "Guest";
        Console.Write("Enter Room Number: ");
        int.TryParse(Console.ReadLine(), out int roomNo);
        Console.Write("Enter Room Type (Single/Double/Suite): ");
        string roomType = Console.ReadLine() ?? "Standard";
        Console.Write("Enter Number of Nights: ");
        int.TryParse(Console.ReadLine(), out int nights);
        Console.Write("Enter Cost Per Night (Rs.): ");
        double.TryParse(Console.ReadLine(), out double costPerNight);
        Console.Write("Enter Additional Services Cost (Rs.): ");
        double.TryParse(Console.ReadLine(), out double extras);

        var booking = new HotelBooking(guest, roomNo, roomType, nights, costPerNight);
        double total = booking.CalculateFinalCharges(extras);

        Console.WriteLine($"\n--- Booking Summary ---");
        Console.WriteLine($"Guest       : {guest}");
        Console.WriteLine($"Room        : {roomNo} ({roomType})");
        Console.WriteLine($"Stay        : {nights} night(s) x Rs.{costPerNight:F2} = Rs.{nights * costPerNight:F2}");
        Console.WriteLine($"Extra Svcs  : Rs.{extras:F2}");
        Console.WriteLine($"Total Bill  : Rs.{total:F2}");
    }
}