using Microsoft.AspNetCore.Mvc;

namespace TaskBoardMvc.Controllers;

[Route("board")]
public class TasksController : Controller
{
    [HttpGet("")]
    [HttpGet("list")]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet("item/{id:int}")]
    public IActionResult Details(int id)
    {
        ViewData["TaskId"] = id;
        return View();
    }
}
