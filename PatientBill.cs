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
        var pb = new PatientBill("Jack", 100, 200, 500);
        Console.WriteLine($"Patient: {pb.PatientName}");
        Console.WriteLine($"Total Medical Bill: ${pb.CalculateTotal()}");
    }
}