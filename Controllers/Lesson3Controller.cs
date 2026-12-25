using Microsoft.AspNetCore.Mvc;

namespace DemoMVC.Controllers
{
    public class Lesson3Controller : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Lesson 3 - Razor View & Layout";
            return View();
        }
    }
}
