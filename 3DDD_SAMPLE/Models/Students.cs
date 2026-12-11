//models 
namespace DDD.SAMPLE3; 
public class Student
{
    //props 
    public int ID { get; set; }
    public string Name { get; set; }= "";
    public string Lastname { get; set; }= "";
    public string  Fullname => Name + " " + Lastname ; 
    public decimal GPA { get; set; }

    public override string ToString()
    {
        return $"{ID} ===> {Fullname} ===>{GPA}";
    }
}