
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Beyazesyashop.Models;
using Beyazesyashop.Data;

public class ProductSpecificationsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductSpecificationsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: PRODUCTSPECIFICATIONS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ProductSpecifications.ToListAsync());
    }

    // GET: PRODUCTSPECIFICATIONS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var productspecification = await _context.ProductSpecifications
            .FirstOrDefaultAsync(m => m.Id == id);
        if (productspecification == null)
        {
            return NotFound();
        }

        return View(productspecification);
    }

    // GET: PRODUCTSPECIFICATIONS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PRODUCTSPECIFICATIONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,SpecificationName,SpecificationValue,ProductId,Product")] ProductSpecification productspecification)
    {
        if (ModelState.IsValid)
        {
            _context.Add(productspecification);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(productspecification);
    }

    // GET: PRODUCTSPECIFICATIONS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var productspecification = await _context.ProductSpecifications.FindAsync(id);
        if (productspecification == null)
        {
            return NotFound();
        }
        return View(productspecification);
    }

    // POST: PRODUCTSPECIFICATIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,SpecificationName,SpecificationValue,ProductId,Product")] ProductSpecification productspecification)
    {
        if (id != productspecification.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(productspecification);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductSpecificationExists(productspecification.Id))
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
        return View(productspecification);
    }

    // GET: PRODUCTSPECIFICATIONS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var productspecification = await _context.ProductSpecifications
            .FirstOrDefaultAsync(m => m.Id == id);
        if (productspecification == null)
        {
            return NotFound();
        }

        return View(productspecification);
    }

    // POST: PRODUCTSPECIFICATIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var productspecification = await _context.ProductSpecifications.FindAsync(id);
        if (productspecification != null)
        {
            _context.ProductSpecifications.Remove(productspecification);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ProductSpecificationExists(int? id)
    {
        return _context.ProductSpecifications.Any(e => e.Id == id);
    }
}
