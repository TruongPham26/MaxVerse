using Microsoft.AspNetCore.Mvc;

namespace MaxVerse.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
