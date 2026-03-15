using System;
using System.Collections.Generic;

public class Student
{
    public string Name { get; set; }
    private List<Course> enrolledCourses = new List<Course>();

    public Student(string name)
    {
        Name = name;
    }

    public void Enroll(Course course)
    {
        enrolledCourses.Add(course);
        Console.WriteLine($"{Name} enrolled in {course.CourseTitle}");
    }

    public double CalculateTotalFees()
    {
        double total = 0;
        foreach (var course in enrolledCourses)
            total += course.Fee;
        return total;
    }

    public static void Run()
    {
        Console.WriteLine("--- Online Course Enrollment System ---");
        Console.Write("Enter Student Name: ");
        string name = Console.ReadLine() ?? "Student";
        var student = new Student(name);

        Console.Write("How many courses to enroll in? ");
        int.TryParse(Console.ReadLine(), out int courseCount);
        if (courseCount <= 0) { Console.WriteLine("No courses entered."); return; }

        for (int i = 1; i <= courseCount; i++)
        {
            Console.WriteLine($"\n--- Course {i} ---");
            Console.Write("Course ID: ");
            int.TryParse(Console.ReadLine(), out int cid);
            Console.Write("Course Title: ");
            string title = Console.ReadLine() ?? "Course";
            Console.Write("Course Fee (Rs.): ");
            double.TryParse(Console.ReadLine(), out double fee);
            student.Enroll(new Course(cid, title, fee));
        }

        Console.WriteLine($"\nTotal Course Fees for {student.Name}: Rs.{student.CalculateTotalFees():F2}");
    }
}