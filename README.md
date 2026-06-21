# Mini ORM-Style Fake Database Mapper

A small C# console project that mimics how real ORMs (like Entity Framework) turn plain objects into SQL — using custom attributes and reflection, with no actual database involved.

## What it does

You decorate a class with attributes describing how it maps to a database table:

```csharp
[Table("employees")]
public class Employee
{
    [PrimaryKey]
    [Column("emp_id")]
    public int Id { get; set; }

    [Column("first_name")]
    public string FirstName { get; set; } = "";

    [Column("last_name")]
    public string LastName { get; set; } = "";
}
```

Hand an instance of that class to `FakeRepository<T>`, and it reads the attributes via reflection to generate the matching SQL `INSERT` statement as a string:

```csharp
var employee = new Employee { Id = 1, FirstName = "Ada", LastName = "Lovelace" };
var repo = new FakeRepository<Employee>();

string sql = repo.GenerateInsert(employee);
Console.WriteLine(sql);
```

```
INSERT INTO employees (emp_id, first_name, last_name) VALUES (1, 'Ada', 'Lovelace');
```

No database connection, no real SQL execution — just string generation, to show how the attribute-reading mechanism behind real ORMs actually works under the hood.

## What this demonstrates

- **Custom attributes** — `TableAttribute`, `ColumnAttribute`, and a marker attribute `PrimaryKeyAttribute` (no constructor, no properties — its only role is to exist or not exist)
- **`AttributeUsage`** restricting each attribute to the correct target (class vs property)
- **Generics** — `FakeRepository<T>` works with any attributed model class, not just `Employee`
- **Reflection** — `typeof(T)`, `GetCustomAttribute<T>()`, `GetProperties()`, and `GetValue()` working together to read both the *metadata* (attribute data) and the *actual instance data* off an object at runtime
- **Type-aware formatting** — deciding whether to wrap a value in quotes based on the property's underlying C# type, the same way a real ORM has to serialize different column types correctly

## Why attributes, here

This pattern — attributes as declarative configuration, read by reflection to drive behavior — is exactly how production frameworks work:

- Entity Framework Core uses `[Table]`, `[Column]`, `[Key]` to map classes to database schemas
- ASP.NET Core uses `[Route]`, `[HttpGet]` to map methods to URLs
- `System.Text.Json` uses `[JsonPropertyName]` to control serialization

This project is a deliberately small-scale version of that same idea, built to understand the mechanism rather than to be production-ready.

## Running it

```bash
dotnet run
```

## Project structure

```
Models/              the Employee class with attributes applied
Attributes/           TableAttribute, ColumnAttribute, PrimaryKeyAttribute
FakeRepository.cs     generic class that reads attributes and builds the SQL string
Program.cs            entry point — builds an Employee and prints the generated SQL
```
