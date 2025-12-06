using Microsoft.AspNetCore.Mvc;
using Inga_07_12_2025.Models;

namespace Inga_07_12_2025.Controllers
{
    public class FormController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Submit(UserContact model)
        {
            if (ModelState.IsValid)
            {
                return View("Confirmation", model); 
            }
            return View("Index", model);
        }

        public IActionResult Confirmation(UserContact model)
        {
            return View(model);
        }
    }
}