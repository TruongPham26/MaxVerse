using Microsoft.AspNetCore.Mvc;

namespace MaxVerse.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Add(int id)
        {
            // logic thêm giỏ hàng
            return RedirectToAction("Index");
        }
    }
}
