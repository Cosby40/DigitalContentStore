using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DigitalContentStore.Data;
using DigitalContentStore.Models;

namespace DigitalContentStore.Controllers
{
    [Authorize]
    public class LearnersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public LearnersController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
        }

        // GET: Learners
        [Authorize(Roles = "Admin,Learner")]
        public async Task<IActionResult> Index(string searchString, string sortOrder)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["NameSort"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["EmailSort"] = sortOrder == "email" ? "email_desc" : "email";
            ViewData["DateSort"] = sortOrder == "date" ? "date_desc" : "date";

            var learners = from l in _context.Learners select l;

            if (!string.IsNullOrEmpty(searchString))
            {
                learners = learners.Where(l =>
                    l.FirstName.Contains(searchString) ||
                    l.LastName.Contains(searchString) ||
                    l.Email.Contains(searchString));
            }

            learners = sortOrder switch
            {
                "name_desc" => learners.OrderByDescending(l => l.LastName),
                "email" => learners.OrderBy(l => l.Email),
                "email_desc" => learners.OrderByDescending(l => l.Email),
                "date" => learners.OrderBy(l => l.DateRegistered),
                "date_desc" => learners.OrderByDescending(l => l.DateRegistered),
                _ => learners.OrderBy(l => l.LastName),
            };

            return View(await learners.ToListAsync());
        }

        // GET: Learners/Details/5
        [Authorize(Roles = "Admin,Learner")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var learner = await _context.Learners.FirstOrDefaultAsync(m => m.Id == id);
            if (learner == null) return NotFound();

            return View(learner);
        }

        // GET: Learners/Create
        [Authorize(Roles = "Learner")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Learners/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Learner")]
        public async Task<IActionResult> Create(Learner learner, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    learner.ImagePath = await SaveImage(imageFile);
                }

                var user = await _userManager.GetUserAsync(User);
                learner.UserId = user?.Id;
                learner.DateRegistered = DateTime.Now;

                _context.Add(learner);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(learner);
        }

        // GET: Learners/Edit/5
        [Authorize(Roles = "Learner")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var learner = await _context.Learners.FindAsync(id);
            if (learner == null) return NotFound();

            return View(learner);
        }

        // POST: Learners/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Learner")]
        public async Task<IActionResult> Edit(int id, Learner learner, IFormFile? imageFile)
        {
            if (id != learner.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        learner.ImagePath = await SaveImage(imageFile);
                    }
                    else
                    {
                        var existing = await _context.Learners.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
                        learner.ImagePath = existing?.ImagePath;
                    }

                    _context.Update(learner);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LearnerExists(learner.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(learner);
        }

        // GET: Learners/Delete/5
        [Authorize(Roles = "Admin,Learner")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var learner = await _context.Learners.FirstOrDefaultAsync(m => m.Id == id);
            if (learner == null) return NotFound();

            return View(learner);
        }

        // POST: Learners/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Learner")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var learner = await _context.Learners.FindAsync(id);
            if (learner != null)
            {
                var user = await _userManager.GetUserAsync(User);
                var roles = await _userManager.GetRolesAsync(user!);

                var deletedRecord = new DeletedRecord
                {
                    RecordType = "Learner",
                    RecordDetails = $"{learner.FirstName} {learner.LastName} ({learner.Email})",
                    DeletedBy = user?.Email ?? "Unknown",
                    DeletedByRole = roles.FirstOrDefault() ?? "Unknown",
                    DateDeleted = DateTime.Now,
                    OriginalRecordId = learner.Id
                };

                _context.DeletedRecords.Add(deletedRecord);
                _context.Learners.Remove(learner);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool LearnerExists(int id)
        {
            return _context.Learners.Any(e => e.Id == id);
        }

        private async Task<string> SaveImage(IFormFile imageFile)
        {
            var uploadsDir = Path.Combine(_env.WebRootPath, "images", "learners");
            Directory.CreateDirectory(uploadsDir);
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(uploadsDir, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }
            return "/images/learners/" + fileName;
        }
    }
}
