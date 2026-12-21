using System.ComponentModel.DataAnnotations;

namespace TaskBoardMvc.Models;

public class BoardTask
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter a task title.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Title should be 3 to 100 characters.")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Please assign someone to this task.")]
    [StringLength(60, ErrorMessage = "Name can't be longer than 60 characters.")]
    public string Assignee { get; set; } = "";

    [Required(ErrorMessage = "Pick a priority level.")]
    [RegularExpression("Low|Medium|High", ErrorMessage = "Priority must be Low, Medium, or High.")]
    public string Priority { get; set; } = "Medium";

    public bool IsCompleted { get; set; }
}
