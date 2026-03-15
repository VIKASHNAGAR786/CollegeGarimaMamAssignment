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
        Console.WriteLine("--- Restaurant Billing with Multiple Orders ---");
        var bill = new RestaurantBill();

        Console.Write("How many dishes to order? ");
        int.TryParse(Console.ReadLine(), out int count);
        if (count <= 0) { Console.WriteLine("No dishes entered."); return; }

        for (int i = 1; i <= count; i++)
        {
            Console.WriteLine($"\n--- Dish {i} ---");
            Console.Write("Dish Name: ");
            string dish = Console.ReadLine() ?? "Dish";
            Console.Write("Price (Rs.): ");
            double.TryParse(Console.ReadLine(), out double price);
            Console.Write("Quantity: ");
            int.TryParse(Console.ReadLine(), out int qty);
            bill.AddOrder(dish, price, qty);
        }

        Console.WriteLine();
        bill.DisplayFinalBill();
    }
}