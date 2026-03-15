using System;

public class InventoryItem
{
    public int ProductId { get; private set; }
    public string ProductName { get; private set; }
    public double Price { get; private set; }
    public int Quantity { get; private set; }

    public InventoryItem(int id, string name, double price, int qty)
    {
        ProductId = id;
        ProductName = name;
        Price = price;
        Quantity = qty;
    }

    public void AddStock(int amount)
    {
        Quantity += amount;
        Console.WriteLine($"Added {amount} units. Total stock: {Quantity}");
    }

    public void UpdateStockAfterSale(int amount)
    {
        if (amount > Quantity)
        {
            Console.WriteLine("Not enough stock.");
            return;
        }
        Quantity -= amount;
        Console.WriteLine($"Sold {amount} units. Remaining stock: {Quantity}");
    }

    public double CalculateTotalValue()
    {
        return Price * Quantity;
    }

    public static void Run()
    {
        var item = new InventoryItem(101, "Laptop", 800.00, 10);
        item.AddStock(5);
        item.UpdateStockAfterSale(3);
        Console.WriteLine($"Total Inventory Value: ${item.CalculateTotalValue()}");
    }
}