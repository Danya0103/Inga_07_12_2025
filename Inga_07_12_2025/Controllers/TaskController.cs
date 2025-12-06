using Microsoft.AspNetCore.Mvc;
using Inga_07_12_2025.Models;
using System.Collections.Generic;
using System.Linq;

namespace Inga_07_12_2025.Controllers
{
    public class TaskController : Controller
    {
        private static List<TaskItem> _todoList = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = "Перевірити контактну форму", IsCompleted = false },
            new TaskItem { Id = 2, Title = "Завершити проект MVC", IsCompleted = true }
        };
        private static int _nextId = 3;

        public IActionResult Index()
        {
            return View(_todoList.OrderBy(t => t.IsCompleted).ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(string title)
        {
            if (!string.IsNullOrWhiteSpace(title))
            {
                _todoList.Add(new TaskItem
                {
                    Id = _nextId++,
                    Title = title,
                    IsCompleted = false
                });
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleComplete(int id)
        {
            var item = _todoList.FirstOrDefault(t => t.Id == id);
            if (item != null)
            {
                item.IsCompleted = !item.IsCompleted;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}