using Microsoft.AspNetCore.Mvc;
using Inga_07_12_2025.Models;
using System.Collections.Generic;
using System.Linq;

namespace Inga_07_12_2025.Controllers
{
    public class PostsController : Controller
    {
        private static List<Post> _posts = new List<Post>
        {
            new Post { Id = 1, Title = "Перший запис", Content = "Текст...", Author = "Адмін" }
        };
        private static int _nextId = 2;
        
        public IActionResult Index()
        {
            return View(_posts);
        }
        
        public IActionResult Create()
        {
            return View();
        }
        
        [HttpPost]
        public IActionResult Create(Post post)
        {
            if (ModelState.IsValid)
            {
                post.Id = _nextId++;
                _posts.Add(post);
                return RedirectToAction(nameof(Index));
            }
            return View(post);
        }
    }
}