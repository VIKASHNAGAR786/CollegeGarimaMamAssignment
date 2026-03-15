using System;

public class PatientBill
{
    public string PatientName { get; set; }
    public double ConsultationFee { get; set; }
    public double MedicineCharges { get; set; }
    public double RoomCharges { get; set; }

    public PatientBill(string name, double consultation, double medicine, double room)
    {
        PatientName = name;
        ConsultationFee = consultation;
        MedicineCharges = medicine;
        RoomCharges = room;
    }

    public double CalculateTotal()
    {
        return ConsultationFee + MedicineCharges + RoomCharges;
    }

    public static void Run()
    {
        Console.WriteLine("--- Hospital Patient Billing System ---");
        Console.Write("Enter Patient Name: ");
        string name = Console.ReadLine() ?? "Patient";
        Console.Write("Enter Consultation Fee (Rs.): ");
        double.TryParse(Console.ReadLine(), out double consult);
        Console.Write("Enter Medicine Charges (Rs.): ");
        double.TryParse(Console.ReadLine(), out double medicine);
        Console.Write("Enter Room Charges (Rs.): ");
        double.TryParse(Console.ReadLine(), out double room);

        var pb = new PatientBill(name, consult, medicine, room);

        Console.WriteLine($"\n--- Patient Bill ---");
        Console.WriteLine($"Patient Name      : {pb.PatientName}");
        Console.WriteLine($"Consultation Fee  : Rs.{pb.ConsultationFee:F2}");
        Console.WriteLine($"Medicine Charges  : Rs.{pb.MedicineCharges:F2}");
        Console.WriteLine($"Room Charges      : Rs.{pb.RoomCharges:F2}");
        Console.WriteLine($"Total Medical Bill: Rs.{pb.CalculateTotal():F2}");
    }
}