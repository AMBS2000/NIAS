using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NIAS.Data;

namespace NIAS.Controllers
{
    public class LibraryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LibraryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // عرض صفحة المكتبة
        public async Task<IActionResult> Library()
        {
            var handouts = await _context.Handouts
                .Where(h => h.IsActive)
                .OrderByDescending(h => h.PublishDate)
                .ToListAsync();

            var exams = await _context.ExamSamples
                .Where(e => e.IsActive)
                .OrderByDescending(e => e.PublishDate)
                .ToListAsync();

            ViewBag.Handouts = handouts;
            ViewBag.Exams = exams;

            return View();
        }
    }
}
