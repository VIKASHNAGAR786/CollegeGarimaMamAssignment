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
        var booking = new HotelBooking("Bob Smith", 101, "Suite", 3, 200);
        double total = booking.CalculateFinalCharges(50); // $50 room service
        Console.WriteLine($"Guest: {booking.GuestName}, Total Bill: ${total}");
    }
}