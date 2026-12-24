namespace TrackerDbDemo.Models;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // One-to-many: one project has many tasks
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
