
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Beyazesyashop.Models;
using Beyazesyashop.Data;

public class FavoritesController : Controller
{
    private readonly ApplicationDbContext _context;

    public FavoritesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: FAVORITES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Favorites.ToListAsync());
    }

    // GET: FAVORITES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(m => m.Id == id);
        if (favorite == null)
        {
            return NotFound();
        }

        return View(favorite);
    }

    // GET: FAVORITES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: FAVORITES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,UserId,User,ProductId,Product,CreatedDate")] Favorite favorite)
    {
        if (ModelState.IsValid)
        {
            _context.Add(favorite);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(favorite);
    }

    // GET: FAVORITES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var favorite = await _context.Favorites.FindAsync(id);
        if (favorite == null)
        {
            return NotFound();
        }
        return View(favorite);
    }

    // POST: FAVORITES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,UserId,User,ProductId,Product,CreatedDate")] Favorite favorite)
    {
        if (id != favorite.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(favorite);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FavoriteExists(favorite.Id))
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
        return View(favorite);
    }

    // GET: FAVORITES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(m => m.Id == id);
        if (favorite == null)
        {
            return NotFound();
        }

        return View(favorite);
    }

    // POST: FAVORITES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var favorite = await _context.Favorites.FindAsync(id);
        if (favorite != null)
        {
            _context.Favorites.Remove(favorite);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool FavoriteExists(int? id)
    {
        return _context.Favorites.Any(e => e.Id == id);
    }
}
