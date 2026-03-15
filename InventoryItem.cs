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
        Console.WriteLine("--- Inventory Management System ---");
        Console.Write("Enter Product ID: ");
        int.TryParse(Console.ReadLine(), out int id);
        Console.Write("Enter Product Name: ");
        string name = Console.ReadLine() ?? "Product";
        Console.Write("Enter Price per unit (Rs.): ");
        double.TryParse(Console.ReadLine(), out double price);
        Console.Write("Enter Initial Quantity in stock: ");
        int.TryParse(Console.ReadLine(), out int qty);

        var item = new InventoryItem(id, name, price, qty);
        Console.WriteLine($"\nProduct '{item.ProductName}' (ID: {item.ProductId}) added. Stock: {qty}, Price: Rs.{item.Price:F2}");

        Console.Write("\nEnter units to add to stock (0 to skip): ");
        if (int.TryParse(Console.ReadLine(), out int addQty) && addQty > 0)
            item.AddStock(addQty);

        Console.Write("Enter units sold (0 to skip): ");
        if (int.TryParse(Console.ReadLine(), out int soldQty) && soldQty > 0)
            item.UpdateStockAfterSale(soldQty);

        Console.WriteLine($"\nTotal Inventory Value: Rs.{item.CalculateTotalValue():F2}");
    }
}