using MaxVerse.Models;
using Microsoft.AspNetCore.Mvc;

namespace MaxVerse.Controllers
{
    public class SanPhamController : Controller
    {
        private readonly AppDbContext _context;

        public SanPhamController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var ds = _context.SanPhams.ToList();
            return View(ds);
        }

        public IActionResult ChiTiet(int id)
        {
            var sp = _context.SanPhams.FirstOrDefault(x => x.MaSP == id);
            return View(sp);
        }
    }
}
