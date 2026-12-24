
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Beyazesyashop.Models;
using Beyazesyashop.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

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
        return View(await _context.ProductImages.Include(p=>p.Product).ToListAsync());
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
        ViewBag.ProductList = new SelectList(_context.Products, "Id", "ProductName");
        //ürün tablosundaki Id ve Name alanlarını kullanarak bir SelectList oluşturur ve ViewBag.ProductId'ye atar.
        //Bu, Create view'inde ürünleri seçmek için kullanılacak bir dropdown listesi sağlar.
        return View();
    }

    // POST: PRODUCTIMAGES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,ImageUrl,IsMainImage,DisplayOrder,ProductId")] ProductImage productimage,IFormFile ImageFile)
    {

        if (ImageFile != null)
        {
            if(ImageFile.Length > 5*1024*1024)
            {
                // Dosyanın boyutunu kontrol eder. Eğer dosya 5 MB'den büyükse, yükleme işlemi yapılmaz.
                ModelState.AddModelError("ImageFile","Dosya boyutu 5 MB'den büyük olamaz.");
                 return View();

            }
            string extension = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();
            // Dosyanın uzantısını kontrol eder.
            // Eğer dosya uzantısı izin verilen uzantılar arasında değilse, yükleme işlemi yapılmaz.
            string[] allowedExtensions = { ".png", ".jpg", ".jpeg",".gif" };
            // İzin verilen dosya uzantılarını belirler.Dizi oluşturuyorum

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("ImageFile", "Sadece PNG, JPG ve JPEG dosyaları yüklenebilir.");
                // Eğer dosya uzantısı izin verilen uzantılar arasında değilse,
                // ModelState'e bir hata ekler ve Create view'ine geri döner.
                return View();
            }



            if (!ImageFile.ContentType.StartsWith("image/"))
            {
                // Dosyanın türünü kontrol eder. Eğer dosya bir resim değilse, yükleme işlemi yapılmaz.
            };
            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Products_Images");
            //wwwroot/images klasörünün yolunu oluşturur. Bu klasör, yüklenen resimlerin kaydedileceği yerdir.
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + ImageFile.FileName;
            // Yüklenen dosya için benzersiz bir dosya adı oluşturur. Bu, aynı ada sahip dosyaların üzerine yazılmasını önler.
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            // Dosyanın kaydedileceği tam yolu oluşturur.

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await ImageFile.CopyToAsync(stream);
            }
            productimage.ImageUrl = "/Products_Images/" + uniqueFileName;
        }
        if (ModelState.IsValid)
        {
            
            _context.Add(productimage);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.ProductList = new SelectList(_context.Products, "Id", "ProductName");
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
        ViewBag.ProductList = new SelectList(_context.Products, "Id", "ProductName");
        return View(productimage);
    }

    // POST: PRODUCTIMAGES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,ImageUrl,IsMainImage,DisplayOrder,ProductId")] ProductImage productimage,IFormFile ImageFile)
    {
        if (id != productimage.Id)
        {
            return NotFound();
        }
        if (ImageFile != null)
        {
            if (ImageFile.Length > 5 * 1024 * 1024)
            {
                // Dosyanın boyutunu kontrol eder. Eğer dosya 5 MB'den büyükse, yükleme işlemi yapılmaz.
                ModelState.AddModelError("ImageFile", "Dosya boyutu 5 MB'den büyük olamaz.");
                return View();

            }
            string extension = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();
            // Dosyanın uzantısını kontrol eder.
            // Eğer dosya uzantısı izin verilen uzantılar arasında değilse, yükleme işlemi yapılmaz.
            string[] allowedExtensions = { ".png", ".jpg", ".jpeg", ".gif" };
            // İzin verilen dosya uzantılarını belirler.Dizi oluşturuyorum

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("ImageFile", "Sadece PNG, JPG ve JPEG dosyaları yüklenebilir.");
                // Eğer dosya uzantısı izin verilen uzantılar arasında değilse,
                // ModelState'e bir hata ekler ve Create view'ine geri döner.
                return View();
            }



            if (!ImageFile.ContentType.StartsWith("image/"))
            {
                // Dosyanın türünü kontrol eder. Eğer dosya bir resim değilse, yükleme işlemi yapılmaz.
            }
            ;
            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Products_Images");
            //wwwroot/images klasörünün yolunu oluşturur. Bu klasör, yüklenen resimlerin kaydedileceği yerdir.
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + ImageFile.FileName;
            // Yüklenen dosya için benzersiz bir dosya adı oluşturur. Bu, aynı ada sahip dosyaların üzerine yazılmasını önler.
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            // Dosyanın kaydedileceği tam yolu oluşturur.

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await ImageFile.CopyToAsync(stream);
            }
            productimage.ImageUrl = "/Products_Images/" + uniqueFileName;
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
        ViewBag.ProductList = new SelectList(_context.Products, "Id", "ProductName");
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
