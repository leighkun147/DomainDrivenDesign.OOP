namespace DDD_SAMPLE2;
using ddd2.models; 
using Microsoft.EntityFrameworkCore;

public class RepositoryContext : DbContext
{
    

    public DbSet<Workshop> Workshops { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Replace with your actual database provider and connection string
            optionsBuilder.UseSqlServer("Server=localhost;Database=WorkshopDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Add custom entity configurations or seed data here
        modelBuilder.entity<Workshop>().HasKey(w => w.id); 
        // primary codes classifier for rows. 
    }
}

