//using DataDrivenDev.Models;: Imports the  Student and Course classes from the Models/ folder so this file knows what they are.
using DataDrivenDev.Models; 
//using Microsoft.EntityFrameworkCore;: Imports EF Core's built-in classes—specifically DbContext, DbSet<T>, DbContextOptionsBuilder, and .UseSqlite().
using Microsoft.EntityFrameworkCore;

namespace DataDrivenDev.Data;
//what is Dbcontext ?
//1, Db context= is the entity frameworks session with the database.
//2, tracks all the operations made on the db until Savechanges + savechangesasync() is called. 
//3, It is a massive, pre-built base class written by Microsoft inside EF Core. It already contains thousands of lines of complex machinery
//4, generates a sql query automatically
//what is Dbset datatype ?

//what do we do when we assign a Dbset<entitymodel> as a prop for the repository context
// why does the repository context inherits the dbcontext class and what methods does it bring ?

public class RepositoryContext : DbContext
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Course> Courses => Set<Course>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            string projectDirectory = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
            string databasePath = Path.Combine(projectDirectory, "app.db");

            optionsBuilder.UseSqlite($"Data Source={databasePath}");
        }
    }
}
