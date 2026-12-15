
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Beyazesyashop.Models;
using Beyazesyashop.Data;

public class CartsController : Controller
{
    private readonly ApplicationDbContext _context;

    public CartsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CARTS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Carts.ToListAsync());
    }

    // GET: CARTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cart = await _context.Carts
            .FirstOrDefaultAsync(m => m.Id == id);
        if (cart == null)
        {
            return NotFound();
        }

        return View(cart);
    }

    // GET: CARTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CARTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,UserId,User,CreatedDate,CartItems")] Cart cart)
    {
        if (ModelState.IsValid)
        {
            _context.Add(cart);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(cart);
    }

    // GET: CARTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cart = await _context.Carts.FindAsync(id);
        if (cart == null)
        {
            return NotFound();
        }
        return View(cart);
    }

    // POST: CARTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,UserId,User,CreatedDate,CartItems")] Cart cart)
    {
        if (id != cart.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(cart);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CartExists(cart.Id))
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
        return View(cart);
    }

    // GET: CARTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cart = await _context.Carts
            .FirstOrDefaultAsync(m => m.Id == id);
        if (cart == null)
        {
            return NotFound();
        }

        return View(cart);
    }

    // POST: CARTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var cart = await _context.Carts.FindAsync(id);
        if (cart != null)
        {
            _context.Carts.Remove(cart);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CartExists(int? id)
    {
        return _context.Carts.Any(e => e.Id == id);
    }
}
