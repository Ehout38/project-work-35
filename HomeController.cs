using Blog35.Models;
using Microsoft.AspNetCore.Mvc;

namespace Blog35.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        List<News> news =
        [
            new(1, "A fresh start", "A short note about making room for new ideas.", new DateTime(2026, 11, 18)),
            new(2, "What I am reading", "Three books that stayed with me this month.", new DateTime(2026, 11, 20)),
            new(3, "Weekend notes", "A few thoughts from a quiet weekend.", new DateTime(2026, 11, 24))
        ];
        return View("~/Views/HomeIndex.cshtml", news);
    }
}
