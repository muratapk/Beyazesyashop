
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Beyazesyashop.Models;
using Beyazesyashop.Data;

public class ProductImagesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductImagesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: PRODUCTIMAGES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ProductImages.ToListAsync());
    }

    // GET: PRODUCTIMAGES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var productimage = await _context.ProductImages
            .FirstOrDefaultAsync(m => m.Id == id);
        if (productimage == null)
        {
            return NotFound();
        }

        return View(productimage);
    }

    // GET: PRODUCTIMAGES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PRODUCTIMAGES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,ImageUrl,IsMainImage,DisplayOrder,ProductId,Product")] ProductImage productimage)
    {
        if (ModelState.IsValid)
        {
            _context.Add(productimage);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(productimage);
    }

    // GET: PRODUCTIMAGES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var productimage = await _context.ProductImages.FindAsync(id);
        if (productimage == null)
        {
            return NotFound();
        }
        return View(productimage);
    }

    // POST: PRODUCTIMAGES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,ImageUrl,IsMainImage,DisplayOrder,ProductId,Product")] ProductImage productimage)
    {
        if (id != productimage.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(productimage);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductImageExists(productimage.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(productimage);
    }

    // GET: PRODUCTIMAGES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var productimage = await _context.ProductImages
            .FirstOrDefaultAsync(m => m.Id == id);
        if (productimage == null)
        {
            return NotFound();
        }

        return View(productimage);
    }

    // POST: PRODUCTIMAGES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var productimage = await _context.ProductImages.FindAsync(id);
        if (productimage != null)
        {
            _context.ProductImages.Remove(productimage);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ProductImageExists(int? id)
    {
        return _context.ProductImages.Any(e => e.Id == id);
    }
}
