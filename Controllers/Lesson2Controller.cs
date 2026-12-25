using Microsoft.AspNetCore.Mvc;

namespace DemoMVC.Controllers
{
    public class Lesson2Controller : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Lesson 2 - Routing & Controller";
            return View();
        }
    }
}
