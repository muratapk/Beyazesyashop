using Beyazesyashop.Data;
using Beyazesyashop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Beyazesyashop.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public IActionResult Index()
        {
            return View();
        }
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public async Task<IActionResult> Product_Details(int id)
        {
            var productone = await _context.Products
     .Include(p => p.Category)
     .Include(p => p.Brand)
     .Include(p => p.ProductImages)
     .FirstOrDefaultAsync(p => p.Id == id);

            return View(productone);
            
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
