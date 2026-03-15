using System;

public class CarRental
{
    public string CustomerName { get; set; }
    public string CarModel { get; set; }
    public int RentalDays { get; set; }
    public double RentPerDay { get; set; }

    public CarRental(string name, string model, int days, double rent)
    {
        CustomerName = name;
        CarModel = model;
        RentalDays = days;
        RentPerDay = rent;
    }

    public double CalculateRent()
    {
        double total = RentalDays * RentPerDay;
        if (RentalDays > 7) total *= 0.9; // 10% discount for > 7 days
        return total;
    }

    public static void Run()
    {
        Console.WriteLine("--- Car Rental Management System ---");
        Console.Write("Enter Customer Name: ");
        string name = Console.ReadLine() ?? "Customer";
        Console.Write("Enter Car Model: ");
        string model = Console.ReadLine() ?? "Car";
        Console.Write("Enter Rental Days: ");
        int.TryParse(Console.ReadLine(), out int days);
        Console.Write("Enter Rent per Day (Rs.): ");
        double.TryParse(Console.ReadLine(), out double rent);

        var rental = new CarRental(name, model, days, rent);
        double baseTotal = days * rent;
        double total = rental.CalculateRent();

        Console.WriteLine($"\n--- Rental Summary ---");
        Console.WriteLine($"Customer    : {rental.CustomerName}");
        Console.WriteLine($"Car Model   : {rental.CarModel}");
        Console.WriteLine($"Duration    : {days} day(s) x Rs.{rent:F2}/day = Rs.{baseTotal:F2}");
        if (days > 7)
            Console.WriteLine($"Discount    : 10% applied (rental > 7 days)");
        Console.WriteLine($"Total Rent  : Rs.{total:F2}");
    }
}