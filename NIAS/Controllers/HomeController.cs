using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NIAS.Data;
using NIAS.Models;
using NIAS.ViewModels;
using System.Diagnostics;

namespace NIAS.Controllers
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
            var model = new HomeViewModel
            {
                Banners = await _context.Banners
                    .Where(b => b.IsActive)
                    .OrderBy(b => b.DisplayOrder)
                    .Take(5)
                    .ToListAsync(),

                NewsEvents = await _context.NewsEvents
                    .Where(n => n.IsActive && n.PublishDate <= DateTime.Now)
                    .OrderByDescending(n => n.PublishDate)
                    .Take(3)
                    .ToListAsync(),

                Statistics = await _context.Statistics
                    .OrderByDescending(s => s.LastUpdate)
                    .FirstOrDefaultAsync() ?? new Statistic()
            };

            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> Search(string query)
        {
            return View();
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
