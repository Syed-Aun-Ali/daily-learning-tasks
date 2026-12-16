using System.ComponentModel.DataAnnotations;

namespace TaskBoardMvc.Models;

public class BoardTask
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Task title is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 100 characters.")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Assignee is required.")]
    public string Assignee { get; set; } = "";

    public string Priority { get; set; } = "Medium";

    public bool IsCompleted { get; set; }
}
