using System;
using System.Collections.Generic;

public class RestaurantBill
{
    private List<(string Dish, double Price, int Qty)> orders = new();

    public void AddOrder(string dish, double price, int qty)
    {
        orders.Add((dish, price, qty));
    }

    public void DisplayFinalBill()
    {
        double subTotal = 0;
        Console.WriteLine("--- Restaurant Bill ---");
        foreach (var order in orders)
        {
            double lineTotal = order.Price * order.Qty;
            subTotal += lineTotal;
            Console.WriteLine($"{order.Qty}x {order.Dish} - ${lineTotal}");
        }
        
        double serviceCharge = subTotal * 0.05;
        Console.WriteLine($"Subtotal: ${subTotal}");
        Console.WriteLine($"Service Charge (5%): ${serviceCharge}");
        Console.WriteLine($"Total Amount Due: ${subTotal + serviceCharge}");
    }

    public static void Run()
    {
        var bill = new RestaurantBill();
        bill.AddOrder("Pizza", 12.0, 1);
        bill.AddOrder("Pasta", 10.0, 2);
        bill.AddOrder("Coke", 2.0, 3);
        bill.DisplayFinalBill();
    }
}