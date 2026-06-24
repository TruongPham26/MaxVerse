using Microsoft.AspNetCore.Mvc;

namespace MaxVerse.Controllers
{
    public class DonHangController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            // tạo đơn hàng
            return View();
        }
    }
}
