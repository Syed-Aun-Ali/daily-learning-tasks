namespace TaskBoardMvc.Models;

public class BoardTask
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Assignee { get; set; } = "";
    public string Priority { get; set; } = "Medium";
    public bool IsCompleted { get; set; }
}
