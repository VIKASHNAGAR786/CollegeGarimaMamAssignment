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
        var rental = new CarRental("Hank", "Sedan", 10, 50);
        Console.WriteLine($"Customer: {rental.CustomerName} rented {rental.CarModel}");
        Console.WriteLine($"Total Rent (discount applied): ${rental.CalculateRent()}");
    }
}