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
        var order = new FoodOrder("Frank");
        order.AddItem("Burger", 2, 5.0);
        order.AddItem("Fries", 1, 2.5);
        Console.WriteLine($"Customer: {order.CustomerName}");
        Console.WriteLine($"Total Bill incl. delivery ($3): ${order.CalculateBill(3.0)}");
    }
}