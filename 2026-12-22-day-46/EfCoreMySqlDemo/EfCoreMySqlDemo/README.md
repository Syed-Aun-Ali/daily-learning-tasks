# EF Core + Pomelo MySQL Demo

Basic .NET 8 setup demonstrating ORM concepts using Entity Framework Core and the Pomelo MySQL provider.

## Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- MySQL Server (running locally or via Docker)
- EF Core CLI tool:
  ```bash
  dotnet tool install --global dotnet-ef
  ```

## Setup

1. Restore packages:
   ```bash
   dotnet restore
   ```

2. Update the connection string in `appsettings.json` with your MySQL credentials.

3. Create and apply the initial migration:
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

4. Run the app:
   ```bash
   dotnet run
   ```

## Installing Packages Manually (Reference)
If setting up from scratch:
```bash
dotnet add package Microsoft.EntityFrameworkCore --version 8.0.11
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.11
dotnet add package Pomelo.EntityFrameworkCore.MySql --version 8.0.2
```
