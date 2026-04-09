using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DigitalContentStore.Data;
using DigitalContentStore.Models;

namespace DigitalContentStore.Controllers
{
    [Authorize]
    public class ContentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public ContentsController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
        }

        // GET: Contents (Browse - all roles)
        [AllowAnonymous]
        public async Task<IActionResult> Index(string searchString, string contentType, string sortOrder)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentType"] = contentType;
            ViewData["TitleSort"] = string.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            ViewData["PriceSort"] = sortOrder == "price" ? "price_desc" : "price";

            var contents = _context.Contents.Include(c => c.ContentCreator).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                contents = contents.Where(c =>
                    c.Title.Contains(searchString) ||
                    c.Description.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(contentType))
            {
                contents = contents.Where(c => c.ContentType == contentType);
            }

            contents = sortOrder switch
            {
                "title_desc" => contents.OrderByDescending(c => c.Title),
                "price" => contents.OrderBy(c => c.Price),
                "price_desc" => contents.OrderByDescending(c => c.Price),
                _ => contents.OrderBy(c => c.Title),
            };

            ViewBag.ContentTypes = await _context.Contents
                .Select(c => c.ContentType)
                .Distinct()
                .ToListAsync();

            return View(await contents.ToListAsync());
        }

        // GET: Contents/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var content = await _context.Contents
                .Include(c => c.ContentCreator)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (content == null) return NotFound();

            // Check if user has purchased this content
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                var learner = await _context.Learners.FirstOrDefaultAsync(l => l.UserId == user!.Id);
                if (learner != null)
                {
                    ViewBag.HasPurchased = await _context.Purchases
                        .AnyAsync(p => p.LearnerId == learner.Id && p.ContentId == id);
                }
            }

            return View(content);
        }

        // GET: Contents/Create
        [Authorize(Roles = "ContentCreator")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Contents/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ContentCreator")]
        public async Task<IActionResult> Create(Content content, IFormFile? imageFile)
        {
            var user = await _userManager.GetUserAsync(User);
            var creator = await _context.ContentCreators.FirstOrDefaultAsync(c => c.UserId == user!.Id);

            if (creator == null)
            {
                ModelState.AddModelError("", "You must create your Content Creator profile first.");
                return View(content);
            }

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    content.ImagePath = await SaveImage(imageFile);
                }

                content.ContentCreatorId = creator.Id;
                content.DateCreated = DateTime.Now;

                _context.Add(content);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(content);
        }

        // GET: Contents/Edit/5
        [Authorize(Roles = "ContentCreator")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var content = await _context.Contents.FindAsync(id);
            if (content == null) return NotFound();

            // Ensure only the owner can edit
            var user = await _userManager.GetUserAsync(User);
            var creator = await _context.ContentCreators.FirstOrDefaultAsync(c => c.UserId == user!.Id);
            if (creator == null || content.ContentCreatorId != creator.Id)
                return Forbid();

            return View(content);
        }

        // POST: Contents/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ContentCreator")]
        public async Task<IActionResult> Edit(int id, Content content, IFormFile? imageFile)
        {
            if (id != content.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        content.ImagePath = await SaveImage(imageFile);
                    }
                    else
                    {
                        var existing = await _context.Contents.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
                        content.ImagePath = existing?.ImagePath;
                    }

                    _context.Update(content);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Contents.Any(e => e.Id == content.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(content);
        }

        // GET: Contents/Delete/5
        [Authorize(Roles = "ContentCreator")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var content = await _context.Contents
                .Include(c => c.ContentCreator)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (content == null) return NotFound();

            return View(content);
        }

        // POST: Contents/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ContentCreator")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var content = await _context.Contents.FindAsync(id);
            if (content != null)
            {
                _context.Contents.Remove(content);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Purchase simulation
        [HttpPost]
        [Authorize(Roles = "Learner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Purchase(int contentId)
        {
            var user = await _userManager.GetUserAsync(User);
            var learner = await _context.Learners.FirstOrDefaultAsync(l => l.UserId == user!.Id);
            var content = await _context.Contents.FindAsync(contentId);

            if (learner == null || content == null)
                return NotFound();

            // Check if already purchased
            var existingPurchase = await _context.Purchases
                .AnyAsync(p => p.LearnerId == learner.Id && p.ContentId == contentId);

            if (!existingPurchase)
            {
                var purchase = new Purchase
                {
                    LearnerId = learner.Id,
                    ContentId = contentId,
                    AmountPaid = content.Price,
                    PurchaseDate = DateTime.Now,
                    PaymentStatus = "Completed"
                };

                _context.Purchases.Add(purchase);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Purchase completed successfully! (Simulation)";
            }
            else
            {
                TempData["Info"] = "You have already purchased this content.";
            }

            return RedirectToAction(nameof(Details), new { id = contentId });
        }

        private async Task<string> SaveImage(IFormFile imageFile)
        {
            var uploadsDir = Path.Combine(_env.WebRootPath, "images", "contents");
            Directory.CreateDirectory(uploadsDir);
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(uploadsDir, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }
            return "/images/contents/" + fileName;
        }
    }
}
