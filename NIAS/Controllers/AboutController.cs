using Microsoft.AspNetCore.Mvc;
using NIAS.Models;
using NIAS.Data; // في حال كنت تستخدم DbContext
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace NIAS.Controllers
{
    public class AboutController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AboutController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> About()
        {
            // جلب أول سجل من الإحصاءات (أو إنشاء واحد افتراضي إن لم يوجد)
            var stats = await _context.Statistics.FirstOrDefaultAsync();

            if (stats == null)
            {
                stats = new Statistic
                {
                    TotalGraduates = 5000,
                    TotalPrograms = 120,
                    TotalPartnerships = 35,
                    TotalAwards = 15
                };

                _context.Statistics.Add(stats);
                await _context.SaveChangesAsync();
            }

            return View(stats);
        }

        public IActionResult histoy()
        {
            return View();
        }

        public IActionResult Vision()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(Contact contact)
        {
            if (ModelState.IsValid)
            {
                contact.SentDate = DateTime.Now;
                _context.Add(contact);
                await _context.SaveChangesAsync();

                ViewBag.Message = "✅ تم إرسال الرسالة بنجاح! سيتم الرد عليك قريبًا.";
                ModelState.Clear(); // لإفراغ النموذج بعد الإرسال
            }

            return View();
        }




    }
}
