# OOP and Data-Driven Development in C#

## Learning syllabus

We will work through these six milestones in order. Each milestone builds on the previous one; pause to run the code and explain the key idea before moving on.

### 1. Tooling and project anatomy

- Read the `.csproj` file and understand its `<PackageReference>` entries.
- Learn the difference between adding a project package with `dotnet add package` and installing a CLI tool with `dotnet tool install`.
- Compare code-first, database-first, and direct database access at a high level.

**Checkpoint:** Identify which dependencies belong to the application and which provide development-time commands.

### 2. Entity classes and C# data modeling

- Map a C# entity class, such as `Student`, to a database table and its properties to columns.
- Understand primary-key conventions such as `Id` and `StudentId`.
- Choose appropriate property types for the data being represented (for example, do not store a numeric GPA as text).
- Learn what the C# `required` modifier does: it requires callers to initialize a member, but does not by itself define every database constraint.

**Checkpoint:** Create a `Student` model and explain the purpose of each property.

### 3. The database context (`DbContext`)

- Create a context class, such as `RepositoryContext : DbContext`.
- Use `DbSet<Student>` to query and work with student entities.
- Configure the SQLite provider and connection string, either through `OnConfiguring` or through options supplied to the context.
- Check the database file's resolved path so you know where it is being created.

**Checkpoint:** Explain how the context connects the application's entity model to the database.

### 4. EF Core migrations

- Generate a migration with `dotnet ef migrations add ...`.
- Apply it with `dotnet ef database update`.
- Understand how migrations record schema changes and create or update the SQLite database and its tables.

**Checkpoint:** Make a small model change, create a migration, and apply it to the database.

### 5. Separation of concerns

- Create a `StudentManager` in a `Managers/` folder to organize student-related operations.
- Keep persistence work separate from `Program.cs`; pass or provide the context using the approach chosen for the project.
- Add a `Controllers/` layer only if the application needs one, and keep it focused on coordinating input/output rather than owning database logic.

**Checkpoint:** Describe the responsibilities of the entity, context, manager, and application entry point.

### 6. CRUD operations and LINQ

- **Create:** Add an entity and persist it with `SaveChanges()` (or `SaveChangesAsync()`).
- **Read:** Query entities with LINQ, materialize results with `ToList()` where appropriate, and display them.
- **Update:** Change a tracked entity and save the changes.
- **Delete:** Remove an entity and save the changes.

**Checkpoint:** Perform each CRUD operation and verify the resulting data in SQLite.
