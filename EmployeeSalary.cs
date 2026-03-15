using System;

public class EmployeeSalary
{
    public int EmployeeId { get; set; }
    public string Name { get; set; }
    public double DailySalary { get; set; }
    public int DaysPresent { get; set; }

    public EmployeeSalary(int id, string name, double dailySalary, int days)
    {
        EmployeeId = id;
        Name = name;
        DailySalary = dailySalary;
        DaysPresent = days;
    }

    public double CalculateMonthlySalary()
    {
        return DailySalary * DaysPresent;
    }

    public static void Run()
    {
        Console.WriteLine("--- Employee Attendance and Salary System ---");
        Console.Write("Enter Employee ID: ");
        int.TryParse(Console.ReadLine(), out int id);
        Console.Write("Enter Employee Name: ");
        string name = Console.ReadLine() ?? "Employee";
        Console.Write("Enter Daily Salary (Rs.): ");
        double.TryParse(Console.ReadLine(), out double daily);
        Console.Write("Enter Number of Days Present this month: ");
        int.TryParse(Console.ReadLine(), out int days);

        var emp = new EmployeeSalary(id, name, daily, days);

        Console.WriteLine($"\n--- Payroll ---");
        Console.WriteLine($"Employee ID   : {emp.EmployeeId}");
        Console.WriteLine($"Employee Name : {emp.Name}");
        Console.WriteLine($"Daily Salary  : Rs.{emp.DailySalary:F2}");
        Console.WriteLine($"Days Present  : {emp.DaysPresent}");
        Console.WriteLine($"Monthly Salary: Rs.{emp.CalculateMonthlySalary():F2}");
    }
}