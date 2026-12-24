namespace TrackerDbDemo.Models;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // Many-to-many via join entity TaskAssignment
    public ICollection<TaskAssignment> Assignments { get; set; } = new List<TaskAssignment>();
}
