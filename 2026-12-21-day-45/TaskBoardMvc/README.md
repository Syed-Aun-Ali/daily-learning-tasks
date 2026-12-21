# TaskBoardMvc

Simple ASP.NET Core MVC task board app.

## What's inside
- `Program.cs` with `RequestTimingMiddleware` and conventional + attribute routing
- `TasksController` CRUD (`Index`, `Details`, `Create`, `Edit`, `Delete`, `ToggleComplete`)
- In-memory task list (`_tasks`) with thread safety
- Data Annotations + duplicate-title server-side validation with Bootstrap error styles (`is-invalid`, `invalid-feedback`, `alert-danger`)

## Run
```bash
dotnet run
```
