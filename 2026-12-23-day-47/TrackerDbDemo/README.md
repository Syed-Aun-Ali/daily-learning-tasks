# TrackerDbDemo (EF Core + Pomelo MySQL)

Demonstrates entities, one-to-many and many-to-many relationships, code-first migrations, and scaffolding from an existing `tracker_db` Phase 2 schema.

## 1. Code-First Migrations (C# -> MySQL)
Use this when your C# models are the source of truth:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## 2. Scaffolding (Existing Phase 2 `tracker_db` -> C#)
Use this when your Phase 2 SQL schema already exists in `tracker_db` and you want to generate entities + `DbContext`:

```bash
dotnet ef dbcontext scaffold "Server=localhost;Port=3306;Database=tracker_db;User=root;Password=your_password;" Pomelo.EntityFrameworkCore.MySql --output-dir Scaffolded/Models --context-dir Scaffolded/Data --context ScaffoldedTrackerDbContext --no-onconfiguring --force
```

Tip: scaffold into a temporary folder (`Scaffolded/`) so you can inspect diffs and avoid overwriting hand-tuned Fluent API rules or custom navigation names.
