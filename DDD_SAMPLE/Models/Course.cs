namespace DataDrivenDev.Models;

public class Course
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public int Credits { get; set; }

    public int StudentId { get; set; }
    public List<Student> Student { get; set; }=new ();
}
