using NIAS.Data;
using NIAS.Models;
using BCrypt.Net;
using Org.BouncyCastle.Crypto.Generators;

public static class SeedData
{
    public static void Initialize(ApplicationDbContext context)
    {
        // =================== إنشاء المشرف الافتراضي ===================
        if (!context.Admins.Any())
        {
            var admin = new Admin
            {
                Name = "Super Admin",
                Email = "admin@nias.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"), // كلمة مرور مشفرة
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            context.Admins.Add(admin);
            context.SaveChanges();
        }

        // =================== التخصصات ===================
        if (!context.Specializations.Any())
        {
            var accounting = new Specialization { Name = "محاسبة", IsActive = true };
            var management = new Specialization { Name = "إدارة", IsActive = true };
            var marketing = new Specialization { Name = "إدارة التسويق", IsActive = true };

            context.Specializations.AddRange(accounting, management, marketing);
            context.SaveChanges();

            // =================== المستويات ===================
            var level1 = new Level { Name = "المستوى الأول", SpecializationId = accounting.Id, IsActive = true };
            var level2 = new Level { Name = "المستوى الثاني", SpecializationId = accounting.Id, IsActive = true };

            var level1_mgmt = new Level { Name = "المستوى الأول", SpecializationId = management.Id, IsActive = true };
            var level2_mgmt = new Level { Name = "المستوى الثاني", SpecializationId = management.Id, IsActive = true };

            var level1_mkt = new Level { Name = "المستوى الأول", SpecializationId = marketing.Id, IsActive = true };
            var level2_mkt = new Level { Name = "المستوى الثاني", SpecializationId = marketing.Id, IsActive = true };

            context.Levels.AddRange(level1, level2, level1_mgmt, level2_mgmt, level1_mkt, level2_mkt);
            context.SaveChanges();

            // =================== المواد ===================
            var accountingSubjects = new List<Subject>
            {
                // المستوى الأول
                new Subject { Name = "مبادئ محاسبة (أ)", LevelId = level1.Id },
                new Subject { Name = "قانون تجاري", LevelId = level1.Id },
                new Subject { Name = "مبادئ اقتصاد جزئي", LevelId = level1.Id },
                new Subject { Name = "مبادئ إدارة", LevelId = level1.Id },
                new Subject { Name = "لغة إنجليزية (1)", LevelId = level1.Id },
                new Subject { Name = "مبادئ وتطبيقات حاسوب", LevelId = level1.Id },

                // المستوى الثاني
                new Subject { Name = "مبادئ محاسبة (ب)", LevelId = level2.Id },
                new Subject { Name = "محاسبة ضريبية", LevelId = level2.Id },
                new Subject { Name = "مبادئ إحصاء", LevelId = level2.Id },
                new Subject { Name = "مدخل الحكم الرشيد", LevelId = level2.Id },
                new Subject { Name = "رياضة مالية", LevelId = level2.Id },
                new Subject { Name = "مبادئ اقتصاد كلي", LevelId = level2.Id },
                new Subject { Name = "محاسبة شركات أشخاص", LevelId = level2.Id },
                new Subject { Name = "محاسبة منشآت مالية", LevelId = level2.Id },
                new Subject { Name = "محاسبة تكاليف", LevelId = level2.Id },
                new Subject { Name = "محاسبة شركات متخصصة (1)", LevelId = level2.Id },
                new Subject { Name = "محاسبة حكومية", LevelId = level2.Id },
                new Subject { Name = "مناهج بحث", LevelId = level2.Id },
                new Subject { Name = "محاسبة شركات أموال", LevelId = level2.Id },
                new Subject { Name = "نظام محاسبي بالحاسوب (يمن سوفت)", LevelId = level2.Id },
                new Subject { Name = "نظام محاسبي موحد", LevelId = level2.Id },
                new Subject { Name = "محاسبة شركات متخصصة (2)", LevelId = level2.Id },
                new Subject { Name = "مراجعة حسابات", LevelId = level2.Id },
                new Subject { Name = "تمويل وإدارة مالية", LevelId = level2.Id },
            };

            var managementSubjects = new List<Subject>
            {
                new Subject { Name = "مبادئ إدارة أعمال", LevelId = level1_mgmt.Id },
                new Subject { Name = "مبادئ اقتصاد جزئي", LevelId = level1_mgmt.Id },
                new Subject { Name = "لغة إنجليزية (1)", LevelId = level1_mgmt.Id },
                new Subject { Name = "مبادئ محاسبة مالية (أ)", LevelId = level1_mgmt.Id },
                new Subject { Name = "قانون إداري", LevelId = level1_mgmt.Id },
                new Subject { Name = "سلوك تنظيمي", LevelId = level1_mgmt.Id },

                new Subject { Name = "مبادئ إدارة عامة", LevelId = level2_mgmt.Id },
                new Subject { Name = "مبادئ إحصاء", LevelId = level2_mgmt.Id },
                new Subject { Name = "مبادئ اقتصاد كلي", LevelId = level2_mgmt.Id },
                new Subject { Name = "مدخل الحكم الرشيد", LevelId = level2_mgmt.Id },
                new Subject { Name = "مبادئ محاسبة مالية (ب)", LevelId = level2_mgmt.Id },
                new Subject { Name = "إدارة موارد بشرية", LevelId = level2_mgmt.Id },
                new Subject { Name = "إدارة مصارف", LevelId = level2_mgmt.Id },
                new Subject { Name = "إدارة الإنتاج والعمليات", LevelId = level2_mgmt.Id },
                new Subject { Name = "نظم معلومات إدارية", LevelId = level2_mgmt.Id },
                new Subject { Name = "مالية عامة", LevelId = level2_mgmt.Id },
                new Subject { Name = "مناهج بحث", LevelId = level2_mgmt.Id },
                new Subject { Name = "تمويل وإدارة مالية", LevelId = level2_mgmt.Id },
                new Subject { Name = "مبادئ إدارة التسويق", LevelId = level2_mgmt.Id },
                new Subject { Name = "إدارة الجودة الشاملة", LevelId = level2_mgmt.Id },
                new Subject { Name = "إدارة مشتريات ومخازن", LevelId = level2_mgmt.Id },
                new Subject { Name = "مهارات اتصال", LevelId = level2_mgmt.Id },
                new Subject { Name = "تطبيقات حاسوب", LevelId = level2_mgmt.Id },
                new Subject { Name = "محاسبة ضريبية", LevelId = level2_mgmt.Id },
            };

            var marketingSubjects = new List<Subject>
            {
                new Subject { Name = "مبادئ إدارة أعمال", LevelId = level1_mkt.Id },
                new Subject { Name = "مبادئ محاسبة مالية (أ)", LevelId = level1_mkt.Id },
                new Subject { Name = "مبادئ اقتصاد جزئي", LevelId = level1_mkt.Id },
                new Subject { Name = "مبادئ تسويق", LevelId = level1_mkt.Id },
                new Subject { Name = "لغة إنجليزية (1)", LevelId = level1_mkt.Id },
                new Subject { Name = "مبادئ وتطبيقات حاسوب", LevelId = level1_mkt.Id },

                new Subject { Name = "مبادئ اقتصاد كلي", LevelId = level2_mkt.Id },
                new Subject { Name = "مبادئ إحصاء", LevelId = level2_mkt.Id },
                new Subject { Name = "مدخل الحكم الرشيد", LevelId = level2_mkt.Id },
                new Subject { Name = "سلوك المستهلك", LevelId = level2_mkt.Id },
                new Subject { Name = "مهارات اتصال", LevelId = level2_mkt.Id },
                new Subject { Name = "مبادئ محاسبة مالية (ب)", LevelId = level2_mkt.Id },
                new Subject { Name = "إدارة المبيعات", LevelId = level2_mkt.Id },
                new Subject { Name = "التسويق الإلكتروني", LevelId = level2_mkt.Id },
                new Subject { Name = "إدارة التسويق الدولي", LevelId = level2_mkt.Id },
                new Subject { Name = "نظم معلومات تسويقية", LevelId = level2_mkt.Id },
                new Subject { Name = "محاسبة إدارية", LevelId = level2_mkt.Id },
                new Subject { Name = "إدارة الجودة الشاملة", LevelId = level2_mkt.Id },
                new Subject { Name = "مشروع تخرج في التسويق", LevelId = level2_mkt.Id },
                new Subject { Name = "تدريب ميداني", LevelId = level2_mkt.Id },
            };

            context.Subjects.AddRange(accountingSubjects);
            context.Subjects.AddRange(managementSubjects);
            context.Subjects.AddRange(marketingSubjects);

            context.SaveChanges();
        }
    }
}
