using DDD.SAMPLE3; 
namespace managers.ddd; 
public interface IStudentManager
{
    //the will add students 
    //remove students 
    //get students info per id 
    //get all students 

    void AddStudent(Student student); 
    void  RemoveStudent(int  id); 
    Student GetStudent(int id);
    List<Student> GetALL();
} 