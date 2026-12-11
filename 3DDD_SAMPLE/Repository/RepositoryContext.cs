//this is our low level module interacting with the db directly 
//the only module with read/write access to the db 

//we should hav a class inheriting from Dbcontext class

using DDD.SAMPLE3;
using Microsoft.EntityFrameworkCore;
namespace repositorycontext; 
public class RepositoryContext: DbContext
{
  public DbSet<Student> Students { get; set; }

    //dbcontext boiler plate method to be overriden 
    //the onconfiguring method 
    protected override void OnConfiguring(DbContextOptionsBuilder optionsbuilder)
    {
        optionsbuilder.UseSqlite("Data Source=Students.db");
    }
   //right after finishing this run dotnet ef migration add initial(or any name by the way) 
   //it will create a plan to create the db in the migrations folder, 
   //then run "dotnet ef database update" :- this will create the app.db
}