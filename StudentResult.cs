using System;

public class StudentResult
{
    public string Name { get; set; }
    public int[] Marks { get; set; } = new int[5];

    public StudentResult(string name, int m1, int m2, int m3, int m4, int m5)
    {
        Name = name;
        Marks[0] = m1; Marks[1] = m2; Marks[2] = m3; Marks[3] = m4; Marks[4] = m5;
    }

    public void DisplayResult()
    {
        int total = 0;
        foreach (int m in Marks) total += m;
        
        double percentage = total / 5.0;
        string grade = percentage >= 80 ? "A" : percentage >= 60 ? "B" : percentage >= 40 ? "C" : "F";

        Console.WriteLine($"Student: {Name}");
        Console.WriteLine($"Total Marks: {total}/500, Percentage: {percentage}%, Grade: {grade}");
    }

    public static void Run()
    {
        var result = new StudentResult("Grace", 85, 90, 78, 88, 76);
        result.DisplayResult();
    }
}