
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Beyazesyashop.Models;
using Beyazesyashop.Data;

public class CouponsController : Controller
{
    private readonly ApplicationDbContext _context;

    public CouponsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: COUPONS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Coupons.ToListAsync());
    }

    // GET: COUPONS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var coupon = await _context.Coupons
            .FirstOrDefaultAsync(m => m.Id == id);
        if (coupon == null)
        {
            return NotFound();
        }

        return View(coupon);
    }

    // GET: COUPONS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: COUPONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,CouponCode,DiscountValue,IsPercentage,MinimumOrderAmount,UsageLimit,UsedCount,StartDate,EndDate,IsActive,Orders")] Coupon coupon)
    {
        if (ModelState.IsValid)
        {
            _context.Add(coupon);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(coupon);
    }

    // GET: COUPONS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var coupon = await _context.Coupons.FindAsync(id);
        if (coupon == null)
        {
            return NotFound();
        }
        return View(coupon);
    }

    // POST: COUPONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,CouponCode,DiscountValue,IsPercentage,MinimumOrderAmount,UsageLimit,UsedCount,StartDate,EndDate,IsActive,Orders")] Coupon coupon)
    {
        if (id != coupon.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(coupon);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CouponExists(coupon.Id))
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
        return View(coupon);
    }

    // GET: COUPONS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var coupon = await _context.Coupons
            .FirstOrDefaultAsync(m => m.Id == id);
        if (coupon == null)
        {
            return NotFound();
        }

        return View(coupon);
    }

    // POST: COUPONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var coupon = await _context.Coupons.FindAsync(id);
        if (coupon != null)
        {
            _context.Coupons.Remove(coupon);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CouponExists(int? id)
    {
        return _context.Coupons.Any(e => e.Id == id);
    }
}
