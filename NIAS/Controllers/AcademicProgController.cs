using Microsoft.AspNetCore.Mvc;

namespace NIAS.Controllers
{
    public class AcademicProgController : Controller
    {
        public IActionResult accounting_diploma()
        {
            return View();
        }

        public IActionResult management_diploma()
        {
            return View();
        }

        public IActionResult marketing_diploma()
        {
            return View();
        }
    }
}
