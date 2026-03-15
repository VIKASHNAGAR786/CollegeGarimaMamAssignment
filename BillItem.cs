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
        var items = new List<BillItem>
        {
            new BillItem("Milk", 2.50, 2),
            new BillItem("Bread", 1.50, 1),
            new BillItem("Eggs", 3.00, 1)
        };

        double subTotal = 0;
        foreach (var item in items) subTotal += (item.Price * item.Quantity);
        
        double discount = subTotal * 0.10; // 10% discount
        double gst = (subTotal - discount) * 0.05; // 5% GST
        double total = subTotal - discount + gst;

        Console.WriteLine($"Subtotal: ${subTotal}");
        Console.WriteLine($"Discount 10%: ${discount}");
        Console.WriteLine($"GST 5%: ${gst}");
        Console.WriteLine($"Final Invoice: ${total}");
    }
}