using Microsoft.AspNetCore.Mvc;
using TaskBoardMvc.Models;

namespace TaskBoardMvc.Controllers;

[Route("board")]
public class TasksController : Controller
{
    private static readonly List<BoardTask> _tasks = new()
    {
        new BoardTask { Id = 1, Title = "Configure MVC pipeline", Assignee = "Bilal", Priority = "High", IsCompleted = true },
        new BoardTask { Id = 2, Title = "Build task cards view", Assignee = "Amina", Priority = "Medium", IsCompleted = false },
        new BoardTask { Id = 3, Title = "Add Bootstrap layout", Assignee = "Tariq", Priority = "Low", IsCompleted = false }
    };

    private static readonly object _lock = new();
    private static int _nextId = 4;

    [HttpGet("")]
    [HttpGet("list")]
    public IActionResult Index()
    {
        List<BoardTask> list;
        lock (_lock)
        {
            list = _tasks.OrderBy(t => t.Id).ToList();
        }
        return View(list);
    }

    [HttpGet("item/{id:int}")]
    public IActionResult Details(int id)
    {
        BoardTask? task;
        lock (_lock)
        {
            task = _tasks.FirstOrDefault(t => t.Id == id);
        }

        if (task == null)
            return NotFound();

        return View(task);
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        return View(new BoardTask());
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Title,Assignee,Priority,IsCompleted")] BoardTask model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var cleanTitle = model.Title.Trim();

        lock (_lock)
        {
            if (_tasks.Any(t => t.Title.Equals(cleanTitle, StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError(nameof(BoardTask.Title), "A task with this title already exists.");
                return View(model);
            }

            _tasks.Add(new BoardTask
            {
                Id = _nextId++,
                Title = cleanTitle,
                Assignee = model.Assignee.Trim(),
                Priority = model.Priority,
                IsCompleted = model.IsCompleted
            });
        }

        TempData["StatusMessage"] = "Task added.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("edit/{id:int}")]
    public IActionResult Edit(int id)
    {
        BoardTask? task;
        lock (_lock)
        {
            task = _tasks.FirstOrDefault(t => t.Id == id);
        }

        if (task == null)
            return NotFound();

        return View(new BoardTask
        {
            Id = task.Id,
            Title = task.Title,
            Assignee = task.Assignee,
            Priority = task.Priority,
            IsCompleted = task.IsCompleted
        });
    }

    [HttpPost("edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [Bind("Id,Title,Assignee,Priority,IsCompleted")] BoardTask model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        var cleanTitle = model.Title.Trim();

        lock (_lock)
        {
            var existing = _tasks.FirstOrDefault(t => t.Id == id);
            if (existing == null)
                return NotFound();

            if (_tasks.Any(t => t.Id != id && t.Title.Equals(cleanTitle, StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError(nameof(BoardTask.Title), "Another task already uses this title.");
                return View(model);
            }

            existing.Title = cleanTitle;
            existing.Assignee = model.Assignee.Trim();
            existing.Priority = model.Priority;
            existing.IsCompleted = model.IsCompleted;
        }

        TempData["StatusMessage"] = "Task updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("delete/{id:int}")]
    public IActionResult Delete(int id)
    {
        BoardTask? task;
        lock (_lock)
        {
            task = _tasks.FirstOrDefault(t => t.Id == id);
        }

        if (task == null)
            return NotFound();

        return View(task);
    }

    [HttpPost("delete/{id:int}")]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        bool removed;
        lock (_lock)
        {
            removed = _tasks.RemoveAll(t => t.Id == id) > 0;
        }

        if (!removed)
            return NotFound();

        TempData["StatusMessage"] = "Task removed.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("toggle/{id:int}")]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleComplete(int id)
    {
        lock (_lock)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
                return NotFound();

            task.IsCompleted = !task.IsCompleted;
        }

        return RedirectToAction(nameof(Index));
    }
}
