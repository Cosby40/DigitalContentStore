using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DigitalContentStore.Data;
using DigitalContentStore.Models;

namespace DigitalContentStore.Controllers
{
    [Authorize]
    public class PromotionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public PromotionsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Promotions
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var promotions = await _context.Promotions
                .Include(p => p.Content)
                .Include(p => p.ContentCreator)
                .OrderByDescending(p => p.StartDate)
                .ToListAsync();

            return View(promotions);
        }

        // GET: Promotions/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var promotion = await _context.Promotions
                .Include(p => p.Content)
                    .ThenInclude(c => c!.ContentCreator)
                .Include(p => p.ContentCreator)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (promotion == null) return NotFound();

            return View(promotion);
        }

        // GET: Promotions/Create
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Contents = new SelectList(await _context.Contents.ToListAsync(), "Id", "Title");
            ViewBag.ContentCreators = new SelectList(await _context.ContentCreators.ToListAsync(), "Id", "FullName");
            return View();
        }

        // POST: Promotions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Promotion promotion, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    promotion.ImagePath = await SaveImage(imageFile);
                }

                _context.Add(promotion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Contents = new SelectList(await _context.Contents.ToListAsync(), "Id", "Title");
            ViewBag.ContentCreators = new SelectList(await _context.ContentCreators.ToListAsync(), "Id", "FullName");
            return View(promotion);
        }

        // GET: Promotions/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var promotion = await _context.Promotions.FindAsync(id);
            if (promotion == null) return NotFound();

            ViewBag.Contents = new SelectList(await _context.Contents.ToListAsync(), "Id", "Title", promotion.ContentId);
            ViewBag.ContentCreators = new SelectList(await _context.ContentCreators.ToListAsync(), "Id", "FullName", promotion.ContentCreatorId);
            return View(promotion);
        }

        // POST: Promotions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Promotion promotion, IFormFile? imageFile)
        {
            if (id != promotion.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        promotion.ImagePath = await SaveImage(imageFile);
                    }
                    else
                    {
                        var existing = await _context.Promotions.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
                        promotion.ImagePath = existing?.ImagePath;
                    }

                    _context.Update(promotion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Promotions.Any(e => e.Id == promotion.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Contents = new SelectList(await _context.Contents.ToListAsync(), "Id", "Title", promotion.ContentId);
            ViewBag.ContentCreators = new SelectList(await _context.ContentCreators.ToListAsync(), "Id", "FullName", promotion.ContentCreatorId);
            return View(promotion);
        }

        // GET: Promotions/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var promotion = await _context.Promotions
                .Include(p => p.Content)
                .Include(p => p.ContentCreator)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (promotion == null) return NotFound();

            return View(promotion);
        }

        // POST: Promotions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var promotion = await _context.Promotions.FindAsync(id);
            if (promotion != null)
            {
                _context.Promotions.Remove(promotion);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SaveImage(IFormFile imageFile)
        {
            var uploadsDir = Path.Combine(_env.WebRootPath, "images", "promotions");
            Directory.CreateDirectory(uploadsDir);
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(uploadsDir, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }
            return "/images/promotions/" + fileName;
        }
    }
}
