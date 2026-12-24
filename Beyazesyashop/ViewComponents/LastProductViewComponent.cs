using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Beyazesyashop.Data;
namespace Beyazesyashop.ViewComponents
{
    public class LastProductViewComponent:ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public LastProductViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var lastProducts = await _context.Products.Include(p => p.Category).Include(p => p.Brand).Include(p=>p.ProductImages).OrderByDescending(p => p.Id).Take(12).ToListAsync();
            return View(lastProducts);
        }
    }
}
