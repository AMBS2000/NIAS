using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NIAS.Data;
using NIAS.Models;

namespace NIAS.Controllers
{
    public class NewsEventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NewsEventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // عرض كل الأخبار والفعاليات
        public async Task<IActionResult> Newsevents()
        {
            var news = await _context.NewsEvents
                .Where(n => n.IsActive && n.PublishDate <= DateTime.Now)
                .OrderByDescending(n => n.PublishDate)
                .ToListAsync();

            return View(news);
        }


        // عرض تفاصيل خبر واحد
        public async Task<IActionResult> newseventsdetals(int id)
        {
            var newsEvent = await _context.NewsEvents
                .FirstOrDefaultAsync(n => n.Id == id && n.IsActive);

            if (newsEvent == null)
                return NotFound();

            return View(newsEvent);
        }

        // معرض الصور
        public async Task<IActionResult> photogallery()
        {
            // جلب الصور النشطة من قاعدة البيانات
            var gallery = await _context.Galeries
                .Where(g => g.IsActive)
                .OrderByDescending(g => g.CreatedAt)
                .ToListAsync();

            // إذا لم توجد صور، نعيد رسالة بسيطة في ViewData
            if (!gallery.Any())
            {
                ViewData["Message"] = "لا توجد صور حالياً في المعرض.";
            }

            return View(gallery);
        }


    }
}
