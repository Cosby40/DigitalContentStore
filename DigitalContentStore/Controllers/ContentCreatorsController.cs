using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DigitalContentStore.Data;
using DigitalContentStore.Models;

namespace DigitalContentStore.Controllers
{
    [Authorize]
    public class ContentCreatorsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public ContentCreatorsController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
        }

        // GET: ContentCreators
        [Authorize(Roles = "Admin,Learner,ContentCreator")]
        public async Task<IActionResult> Index(string searchString, string sortOrder)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["NameSort"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["EmailSort"] = sortOrder == "email" ? "email_desc" : "email";
            ViewData["DateSort"] = sortOrder == "date" ? "date_desc" : "date";

            var creators = from c in _context.ContentCreators.Include(c => c.Contents) select c;

            if (!string.IsNullOrEmpty(searchString))
            {
                creators = creators.Where(c =>
                    c.FirstName.Contains(searchString) ||
                    c.LastName.Contains(searchString) ||
                    c.Email.Contains(searchString));
            }

            creators = sortOrder switch
            {
                "name_desc" => creators.OrderByDescending(c => c.LastName),
                "email" => creators.OrderBy(c => c.Email),
                "email_desc" => creators.OrderByDescending(c => c.Email),
                "date" => creators.OrderBy(c => c.DateRegistered),
                "date_desc" => creators.OrderByDescending(c => c.DateRegistered),
                _ => creators.OrderBy(c => c.LastName),
            };

            return View(await creators.ToListAsync());
        }

        // GET: ContentCreators/Details/5
        [Authorize(Roles = "Admin,Learner,ContentCreator")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var creator = await _context.ContentCreators
                .Include(c => c.Contents)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (creator == null) return NotFound();

            return View(creator);
        }

        // GET: ContentCreators/Create
        [Authorize(Roles = "ContentCreator")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: ContentCreators/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ContentCreator")]
        public async Task<IActionResult> Create(ContentCreator creator, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    creator.ImagePath = await SaveImage(imageFile);
                }

                var user = await _userManager.GetUserAsync(User);
                creator.UserId = user?.Id;
                creator.DateRegistered = DateTime.Now;

                _context.Add(creator);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(creator);
        }

        // GET: ContentCreators/Edit/5
        [Authorize(Roles = "ContentCreator")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var creator = await _context.ContentCreators.FindAsync(id);
            if (creator == null) return NotFound();

            return View(creator);
        }

        // POST: ContentCreators/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ContentCreator")]
        public async Task<IActionResult> Edit(int id, ContentCreator creator, IFormFile? imageFile)
        {
            if (id != creator.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        creator.ImagePath = await SaveImage(imageFile);
                    }
                    else
                    {
                        var existing = await _context.ContentCreators.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
                        creator.ImagePath = existing?.ImagePath;
                    }

                    _context.Update(creator);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContentCreatorExists(creator.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(creator);
        }

        // GET: ContentCreators/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var creator = await _context.ContentCreators.FirstOrDefaultAsync(m => m.Id == id);
            if (creator == null) return NotFound();

            return View(creator);
        }

        // POST: ContentCreators/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var creator = await _context.ContentCreators.FindAsync(id);
            if (creator != null)
            {
                var user = await _userManager.GetUserAsync(User);
                var roles = await _userManager.GetRolesAsync(user!);

                var deletedRecord = new DeletedRecord
                {
                    RecordType = "ContentCreator",
                    RecordDetails = $"{creator.FirstName} {creator.LastName} ({creator.Email})",
                    DeletedBy = user?.Email ?? "Unknown",
                    DeletedByRole = roles.FirstOrDefault() ?? "Unknown",
                    DateDeleted = DateTime.Now,
                    OriginalRecordId = creator.Id
                };

                _context.DeletedRecords.Add(deletedRecord);
                _context.ContentCreators.Remove(creator);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ContentCreatorExists(int id)
        {
            return _context.ContentCreators.Any(e => e.Id == id);
        }

        private async Task<string> SaveImage(IFormFile imageFile)
        {
            var uploadsDir = Path.Combine(_env.WebRootPath, "images", "creators");
            Directory.CreateDirectory(uploadsDir);
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(uploadsDir, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }
            return "/images/creators/" + fileName;
        }
    }
}
