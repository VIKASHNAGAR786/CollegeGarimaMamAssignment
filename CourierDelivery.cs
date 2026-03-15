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
        var courier = new CourierDelivery(5.0, 100);
        Console.WriteLine($"Courier weight: {courier.PackageWeightKg}kg, Distance: {courier.DistanceKm}km");
        Console.WriteLine($"Total Delivery Charge: ${courier.CalculateCharge()}");
    }
}