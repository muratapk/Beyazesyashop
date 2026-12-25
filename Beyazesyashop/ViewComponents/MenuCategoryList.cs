using Microsoft.AspNetCore.Mvc;
using Beyazesyashop.Data;

namespace Beyazesyashop.ViewComponents
{
    public class MenuCategoryList:ViewComponent
    {
        private readonly ApplicationDbContext _context;
        public MenuCategoryList(ApplicationDbContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }
    }
}
