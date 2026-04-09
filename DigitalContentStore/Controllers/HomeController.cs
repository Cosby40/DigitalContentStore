using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DigitalContentStore.Data;
using DigitalContentStore.Models;

namespace DigitalContentStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.FeaturedContents = await _context.Contents
                .Include(c => c.ContentCreator)
                .Where(c => c.IsFeatured)
                .Take(6)
                .ToListAsync();

            ViewBag.ActivePromotions = await _context.Promotions
                .Include(p => p.Content)
                .Include(p => p.ContentCreator)
                .Where(p => p.StartDate <= DateTime.Now && p.EndDate >= DateTime.Now)
                .Take(4)
                .ToListAsync();

            ViewBag.LatestContents = await _context.Contents
                .Include(c => c.ContentCreator)
                .OrderByDescending(c => c.DateCreated)
                .Take(8)
                .ToListAsync();

            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactMessage message)
        {
            if (ModelState.IsValid)
            {
                message.DateSent = DateTime.Now;
                _context.ContactMessages.Add(message);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Your message has been sent successfully! We will get back to you soon.";
                return RedirectToAction(nameof(Contact));
            }
            return View(message);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
