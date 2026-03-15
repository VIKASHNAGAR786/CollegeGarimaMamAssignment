using System;

public class SchoolFee
{
    public string StudentName { get; set; }
    public double TuitionFee { get; set; }
    public double TransportFee { get; set; }
    public double ExamFee { get; set; }

    public SchoolFee(string name, double tuition, double transport, double exam)
    {
        StudentName = name;
        TuitionFee = tuition;
        TransportFee = transport;
        ExamFee = exam;
    }

    public double CalculateTotalFee()
    {
        return TuitionFee + TransportFee + ExamFee;
    }

    public static void Run()
    {
        Console.WriteLine("--- School Fee Management System ---");
        Console.Write("Enter Student Name: ");
        string name = Console.ReadLine() ?? "Student";
        Console.Write("Enter Tuition Fee (Rs.): ");
        double.TryParse(Console.ReadLine(), out double tuition);
        Console.Write("Enter Transport Fee (Rs.): ");
        double.TryParse(Console.ReadLine(), out double transport);
        Console.Write("Enter Exam Fee (Rs.): ");
        double.TryParse(Console.ReadLine(), out double exam);

        var sf = new SchoolFee(name, tuition, transport, exam);

        Console.WriteLine($"\n--- Fee Record ---");
        Console.WriteLine($"Student Name   : {sf.StudentName}");
        Console.WriteLine($"Tuition Fee    : Rs.{sf.TuitionFee:F2}");
        Console.WriteLine($"Transport Fee  : Rs.{sf.TransportFee:F2}");
        Console.WriteLine($"Exam Fee       : Rs.{sf.ExamFee:F2}");
        Console.WriteLine($"Total Payable  : Rs.{sf.CalculateTotalFee():F2}");
    }
}