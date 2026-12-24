using Microsoft.EntityFrameworkCore;
using TrackerDbDemo.Data;
using TrackerDbDemo.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<TrackerDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var app = builder.Build();

app.MapGet("/", () => "tracker_db API is running.");

app.MapGet("/projects", async (TrackerDbContext db) =>
    await db.Projects
        .AsNoTracking()
        .Include(p => p.Tasks)
            .ThenInclude(t => t.Assignments)
                .ThenInclude(a => a.User)
        .ToListAsync());

app.MapPost("/projects", async (Project project, TrackerDbContext db) =>
{
    db.Projects.Add(project);
    await db.SaveChangesAsync();
    return Results.Created($"/projects/{project.Id}", project);
});

app.MapPost("/tasks/{taskId:int}/assign/{userId:int}", async (int taskId, int userId, TrackerDbContext db) =>
{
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

app.Run();
