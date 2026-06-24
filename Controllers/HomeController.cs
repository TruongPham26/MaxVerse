using MaxVerse.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace MaxVerse.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
