using System;

public class LibraryIssue
{
    public string BookTitle { get; set; }
    public string MemberName { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime ReturnDate { get; set; }

    public LibraryIssue(string title, string member, DateTime issueDate, DateTime returnDate)
    {
        BookTitle = title;
        MemberName = member;
        IssueDate = issueDate;
        ReturnDate = returnDate;
    }

    public double CalculateFine(DateTime actualReturnDate)
    {
        if (actualReturnDate <= ReturnDate) return 0;
        int lateDays = (actualReturnDate - ReturnDate).Days;
        return lateDays * 2.0; // $2 per day fine
    }

    public static void Run()
    {
        Console.WriteLine("--- Library Management System ---");
        Console.Write("Enter Book Title: ");
        string title = Console.ReadLine() ?? "Book";
        Console.Write("Enter Member Name: ");
        string member = Console.ReadLine() ?? "Member";
        Console.Write("Enter days ago the book was issued: ");
        int.TryParse(Console.ReadLine(), out int daysAgo);
        Console.Write("Enter allowed loan period (days): ");
        int.TryParse(Console.ReadLine(), out int loanDays);

        DateTime issueDate = DateTime.Today.AddDays(-daysAgo);
        DateTime dueDate = issueDate.AddDays(loanDays);
        DateTime returnDate = DateTime.Today;

        var issue = new LibraryIssue(title, member, issueDate, dueDate);
        double fine = issue.CalculateFine(returnDate);

        Console.WriteLine($"\n--- Library Record ---");
        Console.WriteLine($"Book        : {title}");
        Console.WriteLine($"Member      : {member}");
        Console.WriteLine($"Issue Date  : {issueDate:dd/MM/yyyy}");
        Console.WriteLine($"Due Date    : {dueDate:dd/MM/yyyy}");
        Console.WriteLine($"Return Date : {returnDate:dd/MM/yyyy}");
        if (fine > 0)
            Console.WriteLine($"Late Fine   : Rs.{fine:F2} (Rs.2/day for {(returnDate - dueDate).Days} late day(s))");
        else
            Console.WriteLine("Status      : Returned on time. No fine.");
    }
}