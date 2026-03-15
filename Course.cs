public class Course
{
    public int CourseId { get; set; }
    public string CourseTitle { get; set; }
    public double Fee { get; set; }

    public Course(int id, string title, double fee)
    {
        CourseId = id;
        CourseTitle = title;
        Fee = fee;
    }
}