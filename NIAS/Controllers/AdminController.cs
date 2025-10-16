using Microsoft.AspNetCore.Mvc;
using NIAS.Data;
using NIAS.Models;
using Org.BouncyCastle.Crypto.Generators;

namespace NIAS.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var admin = _context.Admins.FirstOrDefault(a => a.Email == model.Email && a.IsActive);
            if (admin != null && BCrypt.Net.BCrypt.Verify(model.Password, admin.PasswordHash))
            {
                // حفظ جلسة المشرف
                HttpContext.Session.SetInt32("AdminId", admin.Id);
                HttpContext.Session.SetString("AdminName", admin.Name);

                // تحديث آخر تسجيل دخول
                admin.LastLogin = DateTime.Now;
                _context.SaveChanges();

                return RedirectToAction("Dashboard");
            }

            ModelState.AddModelError("", "البريد الإلكتروني أو كلمة المرور غير صحيحة");
            return View(model);
        }

        public IActionResult Dashboard()
        {
            if (!HttpContext.Session.Keys.Contains("AdminId"))
                return RedirectToAction("Login");

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
