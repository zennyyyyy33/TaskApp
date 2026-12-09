using Microsoft.AspNetCore.Mvc;
using TaskApp.Models;

namespace TaskApp.Controllers;

public class TasksController : Controller
{
    // In-memory storage (resets when the app restarts).
    // Swap this for Entity Framework + a database when you're ready.
    private static readonly List<TaskItem> _tasks = new()
    {
        new TaskItem { Id = 1, Title = "Learn ASP.NET Core MVC" },
        new TaskItem { Id = 2, Title = "Build something cool", IsDone = true }
    };
    private static int _nextId = 3;

    public IActionResult Index()
    {
        var tasks = _tasks.OrderBy(t => t.IsDone).ThenByDescending(t => t.Id).ToList();
        return View(tasks);
    }

    [HttpPost]
    public IActionResult Add(string title)
    {
        if (!string.IsNullOrWhiteSpace(title))
        {
            _tasks.Add(new TaskItem { Id = _nextId++, Title = title.Trim() });
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Toggle(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task != null) task.IsDone = !task.IsDone;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        _tasks.RemoveAll(t => t.Id == id);
        return RedirectToAction(nameof(Index));
    }
}
