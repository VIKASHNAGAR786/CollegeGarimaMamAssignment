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
        Console.WriteLine($"Movie: {MovieName}");
        Console.WriteLine($"Tickets: {NumberOfTickets}, Total Cost: ${NumberOfTickets * TicketPrice}");
    }

    public static void Run()
    {
        var booking = new MovieTicketBooking("Avengers", 4, 15.0);
        booking.PrintSummary();
    }
}