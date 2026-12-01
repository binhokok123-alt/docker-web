using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webbanhang.Data;
using webbanhang.Models;

namespace webbanhang.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsAdmin()
        {
            var username = HttpContext.Session.GetString("Username") 
                           ?? Request.Cookies["Username"];
            return string.Equals(username, "admin", StringComparison.OrdinalIgnoreCase);
        }

        private async Task<string> SaveUploadedImageAsync(IFormFile imageFile)
        {
            using var ms = new MemoryStream();
            await imageFile.CopyToAsync(ms);

            var productImage = new ProductImage
            {
                ContentType = string.IsNullOrWhiteSpace(imageFile.ContentType)
                    ? "application/octet-stream"
                    : imageFile.ContentType,
                Data = ms.ToArray()
            };

            _context.ProductImages.Add(productImage);
            await _context.SaveChangesAsync();

            return Url.Action(nameof(Image), "Product", new { id = productImage.Id })
                   ?? $"/Product/Image/{productImage.Id}";
        }

        // GET: /Product/Image/5 (Phục vụ ảnh từ SQL Server để mọi Pod đều đọc được)
        [HttpGet]
        [ResponseCache(Duration = 86400, Location = ResponseCacheLocation.Any)]
        public async Task<IActionResult> Image(int id)
        {
            var img = await _context.ProductImages
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == id);
            if (img == null) return NotFound();
            return File(img.Data, img.ContentType);
        }

        // GET: /Product
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }

        // GET: /Product/Create
        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToAction(nameof(Index));
            return View();
        }

        // POST: /Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile? imageFile)
        {
            if (!IsAdmin()) return RedirectToAction(nameof(Index));

            if (!ModelState.IsValid) return View(product);

            if (imageFile != null && imageFile.Length > 0)
            {
                product.ImageUrl = await SaveUploadedImageAsync(imageFile);
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Product/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin()) return RedirectToAction(nameof(Index));

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // POST: /Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile? imageFile)
        {
            if (!IsAdmin()) return RedirectToAction(nameof(Index));

            if (id != product.Id) return NotFound();

            if (!ModelState.IsValid) return View(product);

            if (imageFile != null && imageFile.Length > 0)
            {
                product.ImageUrl = await SaveUploadedImageAsync(imageFile);
            }

            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Product/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin()) return RedirectToAction(nameof(Index));

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // POST: /Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdmin()) return RedirectToAction(nameof(Index));

            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
