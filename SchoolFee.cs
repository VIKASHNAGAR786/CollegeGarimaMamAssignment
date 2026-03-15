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
        var sf = new SchoolFee("Leo", 1500, 300, 50);
        Console.WriteLine($"Student: {sf.StudentName}");
        Console.WriteLine($"Total Payable Fee: ${sf.CalculateTotalFee()}");
    }
}   