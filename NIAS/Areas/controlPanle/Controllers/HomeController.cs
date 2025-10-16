using Microsoft.AspNetCore.Mvc;

namespace NIAS.Areas.controlPanle.Controllers
{
    [Area("controlPanle")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AdverNews()
        {
            return View();
        }
        public IActionResult CurriculumManagement()
        {
            return View();
        }
        public IActionResult LibraryManagement()
        {
            return View();
        }
        public IActionResult PhotoGalleryManagement()
        {
            return View();
        }
        public IActionResult ReplyContactUs()
        {
            return View();
        }
        public IActionResult GradingSystemManagement()
        {
            return View();
        }
    }
}
