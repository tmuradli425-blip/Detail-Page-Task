using Detail_PageTask.DAL;
using Detail_PageTask.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Detail_PageTask.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var model = new HomeVM
            {
                Sliders = _context.Sliders.ToList(),
                Products = _context.Products.ToList()
            };
            return View(model);
      
        }
        public IActionResult Detail(int id)
        {
            var item = _context.Products.Include(p => p.Category).FirstOrDefault(x => x.Id == id);

            if (item == null) return NotFound();

            return View(item);
        }
    }
}
