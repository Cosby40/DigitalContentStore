using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DigitalContentStore.Data;

namespace DigitalContentStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DeletedRecordsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DeletedRecordsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, string sortOrder)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["UserSort"] = string.IsNullOrEmpty(sortOrder) ? "user_desc" : "";
            ViewData["RoleSort"] = sortOrder == "role" ? "role_desc" : "role";
            ViewData["DateSort"] = sortOrder == "date" ? "date_desc" : "date";
            ViewData["TypeSort"] = sortOrder == "type" ? "type_desc" : "type";

            var records = from r in _context.DeletedRecords select r;

            if (!string.IsNullOrEmpty(searchString))
            {
                records = records.Where(r =>
                    r.DeletedBy.Contains(searchString) ||
                    r.DeletedByRole.Contains(searchString) ||
                    r.RecordDetails.Contains(searchString) ||
                    r.RecordType.Contains(searchString));
            }

            records = sortOrder switch
            {
                "user_desc" => records.OrderByDescending(r => r.DeletedBy),
                "role" => records.OrderBy(r => r.DeletedByRole),
                "role_desc" => records.OrderByDescending(r => r.DeletedByRole),
                "date" => records.OrderBy(r => r.DateDeleted),
                "date_desc" => records.OrderByDescending(r => r.DateDeleted),
                "type" => records.OrderBy(r => r.RecordType),
                "type_desc" => records.OrderByDescending(r => r.RecordType),
                _ => records.OrderBy(r => r.DeletedBy),
            };

            return View(await records.ToListAsync());
        }
    }
}
