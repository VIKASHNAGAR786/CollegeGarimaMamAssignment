using System;

public class MovieTicketBooking
{
    public string MovieName { get; set; }
    public int NumberOfTickets { get; set; }
    public double TicketPrice { get; set; }

    public MovieTicketBooking(string movie, int tickets, double price)
    {
        MovieName = movie;
        NumberOfTickets = tickets;
        TicketPrice = price;
    }

    public void PrintSummary()
    {
        Console.WriteLine($"--- Booking Summary ---");
        Console.WriteLine($"Movie        : {MovieName}");
        Console.WriteLine($"Tickets      : {NumberOfTickets}");
        Console.WriteLine($"Price/Ticket : Rs.{TicketPrice:F2}");
        Console.WriteLine($"Total Cost   : Rs.{NumberOfTickets * TicketPrice:F2}");
    }

    public static void Run()
    {
        Console.WriteLine("--- Movie Ticket Booking System ---");
        Console.Write("Enter Movie Name: ");
        string movie = Console.ReadLine() ?? "Movie";
        Console.Write("Enter Number of Tickets: ");
        int.TryParse(Console.ReadLine(), out int tickets);
        Console.Write("Enter Ticket Price (Rs.): ");
        double.TryParse(Console.ReadLine(), out double price);

        var booking = new MovieTicketBooking(movie, tickets, price);
        Console.WriteLine();
        booking.PrintSummary();
    }
}