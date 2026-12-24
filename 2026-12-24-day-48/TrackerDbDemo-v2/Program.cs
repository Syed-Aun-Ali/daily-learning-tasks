using Microsoft.EntityFrameworkCore;
using TrackerDbDemo.Data;
using TrackerDbDemo.DTOs;
using TrackerDbDemo.Models;
using TaskStatus = TrackerDbDemo.Models.TaskStatus;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<TrackerDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var app = builder.Build();

app.MapGet("/", () => "tracker_db CRUD API is running.");

// -------------------- PROJECTS CRUD --------------------

// GET /projects?search=alpha
app.MapGet("/projects", async (string? search, TrackerDbContext db) =>
{
    var query = db.Projects.AsNoTracking();

    if (!string.IsNullOrWhiteSpace(search))
    {
        var term = search.Trim();
        query = query.Where(p => p.Name.Contains(term) ||
                                 (p.Description != null && p.Description.Contains(term)));
    }

    var projects = await query
        .OrderByDescending(p => p.CreatedAt)
        .Select(p => new ProjectSummaryDto(
            p.Id,
            p.Name,
            p.Description,
            p.CreatedAt,
            p.Tasks.Count(),
            p.Tasks.Count(t => t.Status == TaskStatus.Done)
        ))
        .ToListAsync();

    return Results.Ok(projects);
});

// GET /projects/{id}
app.MapGet("/projects/{id:int}", async (int id, TrackerDbContext db) =>
{
    var project = await db.Projects
        .AsNoTracking()
        .Where(p => p.Id == id)
        .Select(p => new ProjectDetailDto(
            p.Id,
            p.Name,
            p.Description,
            p.CreatedAt,
            p.Tasks
                .OrderBy(t => t.DueDate == null)
                .ThenBy(t => t.DueDate)
                .Select(t => new TaskDto(
                    t.Id,
                    t.Title,
                    t.Status,
                    t.DueDate,
                    t.ProjectId,
                    p.Name,
                    t.Assignments
                        .Select(a => new AssigneeDto(
                            a.UserId,
                            a.User.FullName,
                            a.User.Email,
                            a.AssignedAt))
                        .ToList()))
                .ToList()
        ))
        .FirstOrDefaultAsync();

    return project is null ? Results.NotFound() : Results.Ok(project);
});

// POST /projects
app.MapPost("/projects", async (CreateProjectRequest request, TrackerDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest("Project name is required.");
    }

    var project = new Project
    {
        Name = request.Name.Trim(),
        Description = request.Description?.Trim()
    };

    db.Projects.Add(project);
    await db.SaveChangesAsync();

    return Results.Created($"/projects/{project.Id}", new ProjectSummaryDto(
        project.Id,
        project.Name,
        project.Description,
        project.CreatedAt,
        0,
        0));
});

// PUT /projects/{id}
app.MapPut("/projects/{id:int}", async (int id, UpdateProjectRequest request, TrackerDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest("Project name is required.");
    }

    var project = await db.Projects.FindAsync(id);
    if (project is null)
    {
        return Results.NotFound();
    }

    project.Name = request.Name.Trim();
    project.Description = request.Description?.Trim();
    await db.SaveChangesAsync();

    return Results.NoContent();
});

// DELETE /projects/{id}
app.MapDelete("/projects/{id:int}", async (int id, TrackerDbContext db) =>
{
    var deleted = await db.Projects
        .Where(p => p.Id == id)
        .ExecuteDeleteAsync();

    return deleted == 0 ? Results.NotFound() : Results.NoContent();
});

// -------------------- TASKS CRUD --------------------

// GET /tasks?projectId=1&status=InProgress&search=api
app.MapGet("/tasks", async (int? projectId, TaskStatus? status, string? search, TrackerDbContext db) =>
{
    var query = db.Tasks.AsNoTracking();

    if (projectId.HasValue)
    {
        query = query.Where(t => t.ProjectId == projectId.Value);
    }

    if (status.HasValue)
    {
        query = query.Where(t => t.Status == status.Value);
    }

    if (!string.IsNullOrWhiteSpace(search))
    {
        var term = search.Trim();
        query = query.Where(t => t.Title.Contains(term));
    }

    var tasks = await query
        .OrderBy(t => t.DueDate == null)
        .ThenBy(t => t.DueDate)
        .ThenBy(t => t.Id)
        .Select(t => new TaskDto(
            t.Id,
            t.Title,
            t.Status,
            t.DueDate,
            t.ProjectId,
            t.Project.Name,
            t.Assignments
                .Select(a => new AssigneeDto(
                    a.UserId,
                    a.User.FullName,
                    a.User.Email,
                    a.AssignedAt))
                .ToList()))
        .ToListAsync();

    return Results.Ok(tasks);
});

// GET /tasks/{id}
app.MapGet("/tasks/{id:int}", async (int id, TrackerDbContext db) =>
{
    var task = await db.Tasks
        .AsNoTracking()
        .Where(t => t.Id == id)
        .Select(t => new TaskDto(
            t.Id,
            t.Title,
            t.Status,
            t.DueDate,
            t.ProjectId,
            t.Project.Name,
            t.Assignments
                .Select(a => new AssigneeDto(
                    a.UserId,
                    a.User.FullName,
                    a.User.Email,
                    a.AssignedAt))
                .ToList()))
        .FirstOrDefaultAsync();

    return task is null ? Results.NotFound() : Results.Ok(task);
});

// POST /tasks
app.MapPost("/tasks", async (CreateTaskRequest request, TrackerDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
    {
        return Results.BadRequest("Task title is required.");
    }

    var projectExists = await db.Projects.AnyAsync(p => p.Id == request.ProjectId);
    if (!projectExists)
    {
        return Results.BadRequest($"Project {request.ProjectId} does not exist.");
    }

    var task = new TaskItem
    {
        Title = request.Title.Trim(),
        Status = request.Status,
        DueDate = request.DueDate,
        ProjectId = request.ProjectId
    };

    db.Tasks.Add(task);
    await db.SaveChangesAsync();

    return Results.Created($"/tasks/{task.Id}", new { task.Id, task.Title, task.Status, task.DueDate, task.ProjectId });
});

// PUT /tasks/{id}
app.MapPut("/tasks/{id:int}", async (int id, UpdateTaskRequest request, TrackerDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
    {
        return Results.BadRequest("Task title is required.");
    }

    var task = await db.Tasks.FindAsync(id);
    if (task is null)
    {
        return Results.NotFound();
    }

    task.Title = request.Title.Trim();
    task.Status = request.Status;
    task.DueDate = request.DueDate;
    await db.SaveChangesAsync();

    return Results.NoContent();
});

// DELETE /tasks/{id}
app.MapDelete("/tasks/{id:int}", async (int id, TrackerDbContext db) =>
{
    var deleted = await db.Tasks
        .Where(t => t.Id == id)
        .ExecuteDeleteAsync();

    return deleted == 0 ? Results.NotFound() : Results.NoContent();
});

// -------------------- ASSIGNMENTS --------------------

// POST /tasks/{taskId}/assign/{userId}
app.MapPost("/tasks/{taskId:int}/assign/{userId:int}", async (int taskId, int userId, TrackerDbContext db) =>
{
    var taskExists = await db.Tasks.AnyAsync(t => t.Id == taskId);
    if (!taskExists)
    {
        return Results.NotFound("Task not found.");
    }

    var userExists = await db.Users.AnyAsync(u => u.Id == userId);
    if (!userExists)
    {
        return Results.NotFound("User not found.");
    }

    var exists = await db.TaskAssignments.AnyAsync(a => a.TaskItemId == taskId && a.UserId == userId);
    if (exists)
    {
        return Results.Conflict("User is already assigned to this task.");
    }

    db.TaskAssignments.Add(new TaskAssignment
    {
        TaskItemId = taskId,
        UserId = userId
    });
    await db.SaveChangesAsync();

    return Results.Ok();
});

// DELETE /tasks/{taskId}/assign/{userId}
app.MapDelete("/tasks/{taskId:int}/assign/{userId:int}", async (int taskId, int userId, TrackerDbContext db) =>
{
    var removed = await db.TaskAssignments
        .Where(a => a.TaskItemId == taskId && a.UserId == userId)
        .ExecuteDeleteAsync();

    return removed == 0 ? Results.NotFound() : Results.NoContent();
});

app.Run();
