using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore; // Needed for ExecuteDelete()

namespace DDD2.WorkshopManager;

public class WorkshopManager : IManager
{
    private readonly RepositoryContext _context = new RepositoryContext();

    // Create
    public void AddItem(Workshop workshop)
    {
        _context.Workshops.Add(workshop);
        _context.SaveChanges();
    }

    // Read (Single)
    public Workshop? GetById(int id)
    {
        return _context.Workshops.FirstOrDefault(w => w.Id == id);
    }

    // Read (All)
    public List<Workshop> GetAll()
    {
        return _context.Workshops.ToList();
    }

    // Update
    public void UpdateItem(int id, Workshop updatedWorkshop)
    {
        var existing = GetById(id);
        if (existing is null) return;

        // Map the updated properties here, e.g.:
        // existing.Name = updatedWorkshop.Name;
        // existing.Date = updatedWorkshop.Date;

        _context.SaveChanges();
    }

    // Delete (Single)
    public Workshop? DeleteById(int id)
    {
        var workshop = GetById(id);
        if (workshop is null) return null;

        _context.Workshops.Remove(workshop);
        _context.SaveChanges(); // Must come BEFORE return!

        return workshop;
    }

    // Delete (All)
    public List<Workshop> DeleteAll()
    {
        var allWorkshops = _context.Workshops.ToList();
        
        // Deletes all rows directly in SQLite (EF Core 7+)
        //excutedelete
        _context.Workshops.ExecuteDelete(); 
        
        return allWorkshops;
    }
}
