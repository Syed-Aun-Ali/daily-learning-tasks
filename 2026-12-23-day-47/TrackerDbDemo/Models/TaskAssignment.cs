namespace TrackerDbDemo.Models;

// Explicit join entity so we can store metadata (like AssignedAt)
public class TaskAssignment
{
    public int TaskItemId { get; set; }
    public TaskItem TaskItem { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
}
