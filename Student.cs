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
        var student = new Student("Alice");
        var c1 = new Course(1, "C# Programming", 150.00);
        var c2 = new Course(2, ".NET Basics", 100.00);

        student.Enroll(c1);
        student.Enroll(c2);
        Console.WriteLine($"Total Course Fees for {student.Name}: ${student.CalculateTotalFees()}");
    }
}