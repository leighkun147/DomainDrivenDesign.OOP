//the efcore entity is a C# class whose objects are stored in the database .
//only those classes with objects to be stored in the db as a single row will be considered an entity 
//ef core recognises each row(object) by the prop named Id or id by default. (Primary key)
namespace DataDrivenDev.Models;

public class Student
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int StudentNumber { get; set; }
    public decimal Gpa { get; set; }

    public List<Course> Courses { get; set; } = new();
}
