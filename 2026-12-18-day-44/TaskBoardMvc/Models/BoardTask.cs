using System.ComponentModel.DataAnnotations;

namespace TaskBoardMvc.Models;

public class BoardTask
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Task title is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 100 characters.")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Assignee is required.")]
    [StringLength(60, ErrorMessage = "Assignee name cannot exceed 60 characters.")]
    public string Assignee { get; set; } = "";

    [Required]
    public string Priority { get; set; } = "Medium";

    public bool IsCompleted { get; set; }
}
