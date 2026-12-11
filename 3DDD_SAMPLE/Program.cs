//lets create out context repository 
using DDD.SAMPLE3; 
using repositorycontext;
using SQLitePCL;
using  managers.ddd;
using System.Net;

public class Program
{
    public static void Main(string[] args)
    {
        var context= new RepositoryContext();
        var Manager= new StudentManager(context);
        //created the manager object which will manage my students 

        //manager should add students 
    }
}
