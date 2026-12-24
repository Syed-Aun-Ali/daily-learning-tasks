namespace TrackerDbDemo.Models;

public enum TaskStatus
{
    Todo = 0,
    InProgress = 1,
    Done = 2
}

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public TaskStatus Status { get; set; } = TaskStatus.Todo;
    public DateTime? DueDate { get; set; }

    // Foreign key -> Project
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    // Many-to-many via join entity TaskAssignment
    public ICollection<TaskAssignment> Assignments { get; set; } = new List<TaskAssignment>();
}
