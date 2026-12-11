//lets create out context repository 
using DDD.SAMPLE3; 
using repositorycontext;
using SQLitePCL;
using  managers.ddd;
using System.Net;
using Microsoft.EntityFrameworkCore.Query;

public class Program
{
    public static void Main(string[] args)
    {
        var context= new RepositoryContext();
        var Manager= new StudentManager(context);
        //created the manager object which will manage my students 

        //1. manager should add students 
        Manager.AddStudent(new Student{
            Name= "buddy",
            Lastname = "one", 
            GPA = 4});

        Manager.AddStudent(new Student
        {
            Name="lincoln", Lastname="hailsh", GPA=4
        });
        Student student1=Manager.GetStudent(232343);
        System.Console.WriteLine(student1.ToString());
        var students =  Manager.GetALL();
        foreach (Student student in students) {
              System.Console.WriteLine($"{student.ToString()}");
        }
    }
        
}
