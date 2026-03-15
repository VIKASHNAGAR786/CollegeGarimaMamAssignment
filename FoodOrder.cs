using System;
using System.Collections.Generic;

public class FoodOrder
{
    public string CustomerName { get; set; }
    public List<(string Item, int Qty, double Price)> Items = new();

    public FoodOrder(string name)
    {
        CustomerName = name;
    }

    public void AddItem(string item, int qty, double price)
    {
        Items.Add((item, qty, price));
    }

    public double CalculateBill(double deliveryCharge)
    {
        double total = 0;
        foreach (var i in Items) total += (i.Qty * i.Price);
        return total + deliveryCharge;
    }

    public static void Run()
    {
        Console.WriteLine("--- Online Food Ordering System ---");
        Console.Write("Enter Customer Name: ");
        string name = Console.ReadLine() ?? "Customer";
        var order = new FoodOrder(name);

        Console.Write("How many items to order? ");
        int.TryParse(Console.ReadLine(), out int count);
        if (count <= 0) { Console.WriteLine("No items entered."); return; }

        for (int i = 1; i <= count; i++)
        {
            Console.WriteLine($"\n--- Item {i} ---");
            Console.Write("Food Item: ");
            string item = Console.ReadLine() ?? "Item";
            Console.Write("Quantity: ");
            int.TryParse(Console.ReadLine(), out int qty);
            Console.Write("Price per unit (Rs.): ");
            double.TryParse(Console.ReadLine(), out double price);
            order.AddItem(item, qty, price);
        }

        Console.Write("\nEnter Delivery Charge (Rs.): ");
        double.TryParse(Console.ReadLine(), out double delivery);

        Console.WriteLine($"\n--- Order Summary for {name} ---");
        foreach (var i in order.Items)
            Console.WriteLine($"  {i.Item} x{i.Qty} @ Rs.{i.Price:F2} = Rs.{i.Qty * i.Price:F2}");
        Console.WriteLine($"Delivery Charge : Rs.{delivery:F2}");
        Console.WriteLine($"Total Bill      : Rs.{order.CalculateBill(delivery):F2}");
    }
}