using System;
using System.Collections.Generic;

public class BillItem
{
    public string ItemName { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }

    public BillItem(string name, double price, int qty)
    {
        ItemName = name;
        Price = price;
        Quantity = qty;
    }

    public static void Run()
    {
        Console.WriteLine("--- Supermarket Billing System ---");
        var items = new List<BillItem>();

        Console.Write("How many items to add? ");
        int.TryParse(Console.ReadLine(), out int count);
        if (count <= 0) { Console.WriteLine("No items entered."); return; }

        for (int i = 1; i <= count; i++)
        {
            Console.WriteLine($"\n--- Item {i} ---");
            Console.Write("Item Name: ");
            string name = Console.ReadLine() ?? "Item";
            Console.Write("Price per unit (Rs.): ");
            double.TryParse(Console.ReadLine(), out double price);
            Console.Write("Quantity: ");
            int.TryParse(Console.ReadLine(), out int qty);
            items.Add(new BillItem(name, price, qty));
        }

        Console.Write("\nEnter Discount (%): ");
        double.TryParse(Console.ReadLine(), out double discPct);
        Console.Write("Enter GST (%): ");
        double.TryParse(Console.ReadLine(), out double gstPct);

        double subTotal = 0;
        Console.WriteLine("\n--- Bill ---");
        foreach (var item in items)
        {
            double lineTotal = item.Price * item.Quantity;
            subTotal += lineTotal;
            Console.WriteLine($"  {item.ItemName} x{item.Quantity} @ Rs.{item.Price:F2} = Rs.{lineTotal:F2}");
        }

        double discount = subTotal * (discPct / 100);
        double gst = (subTotal - discount) * (gstPct / 100);
        double total = subTotal - discount + gst;

        Console.WriteLine($"Subtotal        : Rs.{subTotal:F2}");
        Console.WriteLine($"Discount ({discPct}%) : -Rs.{discount:F2}");
        Console.WriteLine($"GST ({gstPct}%)      : +Rs.{gst:F2}");
        Console.WriteLine($"Final Invoice   : Rs.{total:F2}");
    }
}