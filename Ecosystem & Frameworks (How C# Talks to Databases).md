# Ecosystem and Frameworks: How C# Talks to Databases

This guide introduces the tools and libraries used in this project to connect a C# application to a database.

## The main pieces

### NuGet

NuGet is the .NET package manager. It downloads libraries that your project depends on and records project-level dependencies in the `.csproj` file. For example, installing Entity Framework Core's SQLite provider lets your application use the provider's APIs and namespaces.

NuGet packages are commonly restored with `dotnet restore`; package references can be added with `dotnet add package`.

### Entity Framework Core (EF Core)

EF Core is Microsoft's object-relational mapper (ORM). It maps C# entity classes and objects to relational database tables and rows, and translates supported LINQ queries into database queries.

EF Core also provides change tracking: after you add or modify tracked entities, `SaveChanges()` (or `SaveChangesAsync()`) persists those changes to the database.

### SQLite

SQLite is a lightweight, embedded relational database. It does not require a separate database server; the database is stored in a local file, such as `app.db`.

The path in the connection string determines where that file is created. A relative path may resolve from the application's current working directory, which can differ between the project folder and `bin/Debug`.

## Packages and tools used with EF Core

Add these packages to the project when using EF Core with SQLite and migrations:

```sh
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

| Package | Purpose |
| --- | --- |
| `Microsoft.EntityFrameworkCore.Sqlite` | SQLite provider used by the application, including the `UseSqlite(...)` configuration API. |
| `Microsoft.EntityFrameworkCore.Design` | Design-time services used by EF Core tools to inspect the project and build migrations. |
| `Microsoft.EntityFrameworkCore.Tools` | EF Core tooling support for Visual Studio's Package Manager Console. |

Use mutually compatible EF Core package versions, and choose a release that supports the project's target .NET version. Keep the EF Core packages on the same release line.

### `dotnet-ef` command-line tool

Install the EF Core CLI tool if it is not already available:

```sh
dotnet tool install --global dotnet-ef
```

The tool adds commands such as:

```sh
dotnet ef migrations add InitialCreate
dotnet ef database update
```

The first command creates a migration from the current model. The second applies pending migrations to the configured database. Keep the `dotnet-ef` tool version compatible with the project's EF Core packages. A local tool manifest can be used instead of a global install when a project needs a pinned tool version.

## How the pieces fit together

1. Define entity classes, such as `Student`, to describe the application's data.
2. Configure a class derived from `DbContext` and expose entities through `DbSet<Student>`.
3. Configure the SQLite provider and connection string.
4. Create and apply EF Core migrations to create or update the database schema.
5. Query and change entities through the context; call `SaveChanges()` to persist changes.

This project uses the **code-first** workflow: the C# model is the starting point, and migrations keep the database schema in step with model changes. Other workflows include database-first (generate model code from an existing database) and direct SQL or lower-level data access APIs.
