using Microsoft.AspNetCore.Mvc;
using TaskBoardMvc.Models;

namespace TaskBoardMvc.Controllers;

[Route("board")]
public class TasksController : Controller
{
    private static readonly List<BoardTask> Tasks = new()
    {
        new BoardTask { Id = 1, Title = "Configure MVC pipeline", Assignee = "Bilal", Priority = "High", IsCompleted = true },
        new BoardTask { Id = 2, Title = "Build task cards view", Assignee = "Amina", Priority = "Medium", IsCompleted = false },
        new BoardTask { Id = 3, Title = "Add Bootstrap layout", Assignee = "Tariq", Priority = "Low", IsCompleted = false }
    };

    private static readonly object StoreLock = new();
    private static int NextId = 4;

    // GET /board or /board/list
    [HttpGet("")]
    [HttpGet("list")]
    public IActionResult Index()
    {
        List<BoardTask> snapshot;
        lock (StoreLock)
        {
            snapshot = Tasks.OrderBy(t => t.Id).ToList();
        }

        return View(snapshot);
    }

    // GET /board/item/1
    [HttpGet("item/{id:int}")]
    public IActionResult Details(int id)
    {
        BoardTask? task;
        lock (StoreLock)
        {
            task = Tasks.FirstOrDefault(t => t.Id == id);
        }

        if (task == null)
        {
            return NotFound();
        }

        return View(task);
    }

    // GET /board/create
    [HttpGet("create")]
    public IActionResult Create()
    {
        return View(new BoardTask());
    }

    // POST /board/create
    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public IActionResult Create(
        [Bind(nameof(BoardTask.Title), nameof(BoardTask.Assignee), nameof(BoardTask.Priority), nameof(BoardTask.IsCompleted))]
        BoardTask model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        lock (StoreLock)
        {
            var created = new BoardTask
            {
                Id = NextId++,
                Title = model.Title.Trim(),
                Assignee = model.Assignee.Trim(),
                Priority = NormalizePriority(model.Priority),
                IsCompleted = model.IsCompleted
            };

            Tasks.Add(created);
        }

        TempData["StatusMessage"] = "Task created.";
        return RedirectToAction(nameof(Index));
    }

    // GET /board/edit/1
    [HttpGet("edit/{id:int}")]
    public IActionResult Edit(int id)
    {
        BoardTask? existing;
        lock (StoreLock)
        {
            existing = Tasks.FirstOrDefault(t => t.Id == id);
        }

        if (existing == null)
        {
            return NotFound();
        }

        var editModel = new BoardTask
        {
            Id = existing.Id,
            Title = existing.Title,
            Assignee = existing.Assignee,
            Priority = existing.Priority,
            IsCompleted = existing.IsCompleted
        };

        return View(editModel);
    }

    // POST /board/edit/1
    [HttpPost("edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(
        int id,
        [Bind(nameof(BoardTask.Id), nameof(BoardTask.Title), nameof(BoardTask.Assignee), nameof(BoardTask.Priority), nameof(BoardTask.IsCompleted))]
        BoardTask model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        lock (StoreLock)
        {
            var existing = Tasks.FirstOrDefault(t => t.Id == id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Title = model.Title.Trim();
            existing.Assignee = model.Assignee.Trim();
            existing.Priority = NormalizePriority(model.Priority);
            existing.IsCompleted = model.IsCompleted;
        }

        TempData["StatusMessage"] = "Task updated.";
        return RedirectToAction(nameof(Index));
    }

    // GET /board/delete/1
    [HttpGet("delete/{id:int}")]
    public IActionResult Delete(int id)
    {
        BoardTask? existing;
        lock (StoreLock)
        {
            existing = Tasks.FirstOrDefault(t => t.Id == id);
        }

        if (existing == null)
        {
            return NotFound();
        }

        return View(existing);
    }

    // POST /board/delete/1
    [HttpPost("delete/{id:int}")]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        bool removed;
        lock (StoreLock)
        {
            removed = Tasks.RemoveAll(t => t.Id == id) > 0;
        }

        if (!removed)
        {
            return NotFound();
        }

        TempData["StatusMessage"] = "Task deleted.";
        return RedirectToAction(nameof(Index));
    }

    // POST /board/toggle/1
    [HttpPost("toggle/{id:int}")]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleComplete(int id)
    {
        lock (StoreLock)
        {
            var task = Tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
            {
                return NotFound();
            }

            task.IsCompleted = !task.IsCompleted;
        }

        return RedirectToAction(nameof(Index));
    }

    private static string NormalizePriority(string? priority)
    {
        return priority?.Trim() switch
        {
            "Low" => "Low",
            "High" => "High",
            _ => "Medium"
        };
    }
}
