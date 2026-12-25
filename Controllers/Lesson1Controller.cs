using Microsoft.AspNetCore.Mvc;

namespace DemoMVC.Controllers
{
    public class Lesson1Controller : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Lesson 1 - Giới thiệu ASP.NET Core MVC";
            return View();
        }
    }
}
