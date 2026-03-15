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
        var emp = new EmployeeSalary(1, "David", 120, 22);
        Console.WriteLine($"Employee: {emp.Name} (ID: {emp.EmployeeId})");
        Console.WriteLine($"Monthly Salary: ${emp.CalculateMonthlySalary()}");
    }
}