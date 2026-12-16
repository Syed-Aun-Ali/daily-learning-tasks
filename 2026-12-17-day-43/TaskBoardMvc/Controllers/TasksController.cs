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

    private static int _nextId = 4;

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

    [HttpGet("create")]
    public IActionResult Create()
    {
        return View(new BoardTask());
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public IActionResult Create(BoardTask newTask)
    {
        if (!ModelState.IsValid)
        {
            return View(newTask);
        }

        newTask.Id = _nextId++;
        newTask.Title = newTask.Title.Trim();
        newTask.Assignee = newTask.Assignee.Trim();
        SampleTasks.Add(newTask);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("toggle/{id:int}")]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleComplete(int id)
    {
        var task = SampleTasks.FirstOrDefault(t => t.Id == id);
        if (task != null)
        {
            task.IsCompleted = !task.IsCompleted;
        }

        return RedirectToAction(nameof(Index));
    }
}
