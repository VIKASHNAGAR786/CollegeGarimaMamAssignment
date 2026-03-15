using System;

public class CourierDelivery
{
    public double PackageWeightKg { get; set; }
    public double DistanceKm { get; set; }

    public CourierDelivery(double weight, double distance)
    {
        PackageWeightKg = weight;
        DistanceKm = distance;
    }

    public double CalculateCharge()
    {
        return (PackageWeightKg * 2.5) + (DistanceKm * 0.5); // base rule
    }

    public static void Run()
    {
        Console.WriteLine("--- Courier Delivery Charge System ---");
        Console.Write("Enter Package Weight (kg): ");
        double.TryParse(Console.ReadLine(), out double weight);
        Console.Write("Enter Distance (km): ");
        double.TryParse(Console.ReadLine(), out double distance);

        var courier = new CourierDelivery(weight, distance);

        Console.WriteLine($"\n--- Delivery Charges ---");
        Console.WriteLine($"Package Weight    : {courier.PackageWeightKg} kg");
        Console.WriteLine($"Distance          : {courier.DistanceKm} km");
        Console.WriteLine($"Rate              : Rs.2.5/kg + Rs.0.5/km");
        Console.WriteLine($"Total Charge      : Rs.{courier.CalculateCharge():F2}");
    }
}