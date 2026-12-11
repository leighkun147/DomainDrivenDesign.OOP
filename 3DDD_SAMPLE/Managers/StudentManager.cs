using DDD.SAMPLE3; 
using repositorycontext;
using SQLitePCL;
namespace managers.ddd;

public class StudentManager : IStudentManager
{
    private readonly RepositoryContext Context;
    //pass the repository context to the constructor 

    //the repository and the student manager will have an agrregation relation ship 
    //we dont new it inside teh constroctor we do a constructor injection 
    public StudentManager(RepositoryContext context)
    {
      Context=context;
    }
    public void AddStudent(Student student)
    {
        Context.Students.Add(student);

        //always dont forget to save changes 

        Context.SaveChanges();
    }

    public List<Student> GetALL()
    {
     return Context.Students.ToList<Student>();
    }

    public Student GetStudent(int id)
    {
        var student= Context.Students.Find(id);
        if (student == null) throw new Exception("student not here buddy"); 
        else return student; 
       
    }

   
    public void  RemoveStudent(int  id)
    { 
       var student = GetStudent(id);
        if (student == null)
        {
            throw new Exception("student not found!");
        }else  Context.Students.Remove(student);
         
        Context.SaveChanges();
    }
}