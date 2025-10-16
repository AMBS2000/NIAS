using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NIAS.Data;
using NIAS.Models;

namespace NIAS.Controllers
{
    public class ServicesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ServicesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: برنامج المحاضرات
        // ✅ عرض صفحة برنامج المحاضرات — تحميل التخصصات فقط
        public async Task<IActionResult> class_schedule()
        {
            var specializations = await _context.Specializations
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .ToListAsync();

            ViewData["Specializations"] = specializations;

            return View();
        }

        // ✅ أكشن فرعي (API) لإرجاع المستويات الخاصة بتخصص محدد
        [HttpGet]
        public async Task<IActionResult> GetLevelsBySpecialization(int specializationId)
        {
            var levels = await _context.Levels
                .Where(l => l.IsActive && l.SpecializationId == specializationId)
                .OrderBy(l => l.Name)
                .Select(l => new
                {
                    l.Id,
                    l.Name
                })
                .ToListAsync();

            return Json(levels);
        }
        // AJAX: جلب صورة برنامج المحاضرات بناءً على التخصص والمستوى
        [HttpGet]
        public async Task<JsonResult> GetLectureSchedule(int specializationId, int levelId)
        {
            var schedule = await _context.LectureSchedules
                .Include(s => s.Specialization)
                .Include(s => s.Level)
                .FirstOrDefaultAsync(s =>
                    s.IsActive &&
                    s.SpecializationId == specializationId &&
                    s.LevelId == levelId);

            if (schedule != null)
            {
                return Json(new
                {
                    success = true,
                    imageUrl = string.IsNullOrEmpty(schedule.ImagePath) ? null : $"/uploads/schedules/{schedule.ImagePath}",
                    specialization = schedule.Specialization?.Name,
                    level = schedule.Level?.Name,
                    semester = schedule.Semester,
                    academicYear = schedule.AcademicYear,
                    publishDate = schedule.PublishDate.ToString("dd MMMM yyyy")
                });
            }

            return Json(new { success = false, message = "لا يوجد برنامج محاضرات متاح لهذا التخصص والمستوى." });
        }
//-----------------------------------------------------------------------------------------------
        // عرض الخطة الدراسية
        public async Task<IActionResult> study_plan()
        {
            var plan = await _context.StudyPlans
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.PublishDate)
                .FirstOrDefaultAsync();

            return View(plan);



        }
//-----------------------------------------------------------------------------------------------
        // نظام الالكتروني للنتائج الفصلية
        public IActionResult results_inquiry()
        {
            ViewBag.Specializations = _context.Specializations
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .ToList();

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GetStudentResults(ResultInquiryRequest request)
        {
            try
            {
                // التحقق من الطالب
                var student = await _context.Students
                    .Include(s => s.Specialization)
                    .Include(s => s.Level)
                    .FirstOrDefaultAsync(s =>
                        s.RegistrationNumber == request.RegistrationNumber &&
                        s.SpecializationId == request.SpecializationId);

                if (student == null)
                {
                    return new JsonResult(new { success = false, message = "لم يتم العثور على الطالب. يرجى التحقق من رقم القيد والتخصص." })
                    {
                        ContentType = "application/json"
                    };
                }

                // جلب النتائج
                var results = await _context.StudentResults
                    .Include(sr => sr.Subject)
                    .Where(sr => sr.StudentId == student.Id)
                    .ToListAsync();

                if (!results.Any())
                {
                    return new JsonResult(new { success = false, message = "لا توجد نتائج للطالب في الفصل الدراسي المحدد." })
                    {
                        ContentType = "application/json"
                    };
                }

                // حساب الإحصاءات
                var average = results.Average(r => r.Grade);
                var totalSubjects = results.Count;
                var passedSubjects = results.Count(r => r.Grade >= 60);
                var failedSubjects = totalSubjects - passedSubjects;
                var overallStatus = failedSubjects == 0 ? "ناجح" : "راسب";

                // إنشاء كائن JSON بسيط بدون مراجع EF
                var viewModel = new
                {
                    student = new
                    {
                        name = student.Name,
                        registrationNumber = student.RegistrationNumber,
                        specialization = student.Specialization.Name,
                        level = student.Level.Name,
                        studySystem = student.StudySystem
                    },
                    results = results.Select(r => new
                    {
                        subjectName = r.Subject.Name,
                        grade = r.Grade
                    }),
                    average = Math.Round(average, 2),
                    totalSubjects,
                    passedSubjects,
                    failedSubjects,
                    overallStatus
                };

                // إرجاع JSON صالح
                return new JsonResult(new { success = true, data = viewModel })
                {
                    ContentType = "application/json"
                };
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = "حدث خطأ أثناء جلب البيانات. يرجى المحاولة مرة أخرى." })
                {
                    ContentType = "application/json"
                };
            }
        }
//-----------------------------------------------------------------------------------------------
        // GET: برنامج الامتحانات
        // ✅ عرض صفحة برنامج الامتحانات — تحميل التخصصات فقط
        public async Task<IActionResult> exam_schedule()
        {
            // جلب التخصصات النشطة فقط لترتيب القائمة
            var specializations = await _context.Specializations
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .ToListAsync();

            ViewData["Specializations"] = specializations;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> _GetLevelsBySpecialization(int specializationId)
        {
            var levels = await _context.Levels
                .Where(l => l.IsActive && l.SpecializationId == specializationId)
                .OrderBy(l => l.Name)
                .Select(l => new
                {
                    l.Id,
                    l.Name
                }).ToListAsync();

            return Json(levels);
        }

        [HttpGet]
        public async Task<JsonResult> GetExamSchedule(int specializationId, int levelId)
        {
            var schedule = await _context.ExamSchedules
                .Include(s => s.Level)
                .Include(s => s.Specialization)
                .FirstOrDefaultAsync(s =>
                    s.IsActive &&
                    s.SpecializationId == specializationId &&
                    s.LevelId == levelId);

            if (schedule != null)
            {
                return Json(new
                {
                    success = true,
                    imageUrl = string.IsNullOrEmpty(schedule.ImagePath)
                        ? null
                        : $"/uploads/exams/{schedule.ImagePath}",
                    specialization = schedule.Specialization?.Name,
                    level = schedule.Level?.Name,
                    semester = schedule.Semester,
                    academicYear = schedule.AcademicYear,
                    publishDate = schedule.PublishDate.ToString("dd MMMM yyyy"),
                    updatedAt = schedule.UpdatedAt.ToString("dd MMMM yyyy")
                });
            }

            return Json(new
            {
                success = false,
                message = "لا يوجد جدول امتحانات متاح لهذا التخصص والمستوى."
            });
        }

    }
}