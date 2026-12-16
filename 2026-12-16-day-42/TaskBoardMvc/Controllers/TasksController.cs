using Microsoft.AspNetCore.Mvc;
using TaskBoardMvc.Models;

namespace TaskBoardMvc.Controllers;

[Route("board")]
public class TasksController : Controller
{
    private static readonly List<BoardTask> SampleTasks = new()
    {
        new BoardTask { Id = 1, Title = "Configure MVC pipeline", Assignee = "Bilal", Priority = "High", IsCompleted = true },
        new BoardTask { Id = 2, Title = "Build task cards view", Assignee = "Amina", Priority = "Medium", IsCompleted = false },
        new BoardTask { Id = 3, Title = "Add Bootstrap layout", Assignee = "Tariq", Priority = "Low", IsCompleted = false }
    };

    [HttpGet("")]
    [HttpGet("list")]
    public IActionResult Index()
    {
        return View(SampleTasks);
    }

    [HttpGet("item/{id:int}")]
    public IActionResult Details(int id)
    {
        var task = SampleTasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            return NotFound();
        }

        return View(task);
    }
}
