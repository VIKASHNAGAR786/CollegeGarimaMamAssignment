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
        var issue = new LibraryIssue("C# in Depth", "Charlie", DateTime.Now.AddDays(-20), DateTime.Now.AddDays(-5));
        Console.WriteLine($"Book: {issue.BookTitle} borrowed by {issue.MemberName}");
        Console.WriteLine($"Fine: ${issue.CalculateFine(DateTime.Now)}");
    }
}