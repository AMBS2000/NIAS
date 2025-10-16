using Microsoft.EntityFrameworkCore;
using NIAS.Models;
using NIAS.Models;

namespace NIAS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // 🧾 جداول المحتوى
        public DbSet<Banner> Banners { get; set; }
        public DbSet<Galery> Galeries { get; set; }
        public DbSet<NewsEvent> NewsEvents { get; set; }
        public DbSet<Statistic> Statistics { get; set; }

        // 🧠 جداول تعليمية
        public DbSet<Handout> Handouts { get; set; }
        public DbSet<ExamSample> ExamSamples { get; set; }

        // 🗂️ جداول الخطة الدراسية
        public DbSet<StudyPlan> StudyPlans { get; set; }

        // 🎓 جداول أكاديمية
        public DbSet<Specialization> Specializations { get; set; }
        public DbSet<Level> Levels { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentResult> StudentResults { get; set; }

        // 🗓️ جداول الجداول الدراسية والامتحانات
        public DbSet<LectureSchedule> LectureSchedules { get; set; }
        public DbSet<ExamSchedule> ExamSchedules { get; set; }
        public DbSet<Admin> Admins { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ========== Banner ==========
            modelBuilder.Entity<Banner>(entity =>
            {
                entity.Property(b => b.Title).HasMaxLength(200).IsRequired();
                entity.Property(b => b.ShortDescription).HasMaxLength(500).IsRequired();
                entity.Property(b => b.ImagePath).HasMaxLength(500);
                entity.Property(b => b.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.Property(b => b.UpdatedAt).HasDefaultValueSql("GETDATE()");
            });

            // ========== NewsEvent ==========
            modelBuilder.Entity<NewsEvent>(entity =>
            {
                entity.Property(n => n.ImagePath).HasMaxLength(500);
            });

            // ========== Statistic ==========
            modelBuilder.Entity<Statistic>(entity =>
            {
                entity.Property(s => s.LastUpdate).HasDefaultValueSql("GETDATE()");
            });

            // ========== StudyPlan ==========
            modelBuilder.Entity<StudyPlan>(entity =>
            {
                entity.Property(p => p.AcademicYear).HasMaxLength(20);
                entity.Property(p => p.ImagePath).HasMaxLength(500);
                entity.Property(p => p.PublishDate).HasDefaultValueSql("GETDATE()");
            });

            // ========== Specialization ==========
            modelBuilder.Entity<Specialization>(entity =>
            {
                entity.Property(s => s.Name).HasMaxLength(100).IsRequired();
                entity.Property(s => s.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.Property(s => s.UpdatedAt).HasDefaultValueSql("GETDATE()");
            });

            // ========== Level ==========
            modelBuilder.Entity<Level>(entity =>
            {
                entity.Property(l => l.Name).HasMaxLength(50).IsRequired();
                entity.Property(l => l.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.Property(l => l.UpdatedAt).HasDefaultValueSql("GETDATE()");

                entity.HasOne(l => l.Specialization)
                      .WithMany(s => s.Levels)
                      .HasForeignKey(l => l.SpecializationId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ========== Subject ==========
            modelBuilder.Entity<Subject>(entity =>
            {
                entity.Property(s => s.Name).HasMaxLength(100).IsRequired();
                entity.HasOne(s => s.Level)
                      .WithMany(l => l.Subjects)
                      .HasForeignKey(s => s.LevelId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ========== Student ==========
            modelBuilder.Entity<Student>(entity =>
            {
                entity.Property(s => s.Name).HasMaxLength(100).IsRequired();
                entity.Property(s => s.RegistrationNumber).HasMaxLength(20).IsRequired();
                entity.Property(s => s.StudySystem).HasMaxLength(50).HasDefaultValue("منتظم");
                entity.Property(s => s.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.Property(s => s.UpdatedAt).HasDefaultValueSql("GETDATE()");

                entity.HasOne(s => s.Specialization)
                      .WithMany(sp => sp.Students)
                      .HasForeignKey(s => s.SpecializationId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.Level)
                      .WithMany(l => l.Students)
                      .HasForeignKey(s => s.LevelId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ========== StudentResult ==========
            modelBuilder.Entity<StudentResult>(entity =>
            {
                entity.Property(r => r.Semester).HasMaxLength(20).IsRequired();
                entity.Property(r => r.AcademicYear).HasMaxLength(20).IsRequired();
                entity.Property(r => r.GradePoint).HasMaxLength(10);
                entity.Property(r => r.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.Property(r => r.UpdatedAt).HasDefaultValueSql("GETDATE()");

                entity.HasOne(r => r.Student)
                      .WithMany()
                      .HasForeignKey(r => r.StudentId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(r => r.Subject)
                      .WithMany()
                      .HasForeignKey(r => r.SubjectId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ========== Handout ==========
            modelBuilder.Entity<Handout>(entity =>
            {
                entity.Property(h => h.Name).HasMaxLength(200);
                entity.Property(h => h.FilePath).HasMaxLength(500);
            });

            // ========== ExamSample ==========
            modelBuilder.Entity<ExamSample>(entity =>
            {
                entity.Property(e => e.Name).HasMaxLength(200);
                entity.Property(e => e.FilePath).HasMaxLength(500);
            });

            // ========== LectureSchedule ==========
            modelBuilder.Entity<LectureSchedule>(entity =>
            {
                entity.Property(ls => ls.Semester).HasMaxLength(20).IsRequired();
                entity.Property(ls => ls.AcademicYear).HasMaxLength(20).IsRequired();
                entity.Property(ls => ls.ImagePath).HasMaxLength(500);
                entity.Property(ls => ls.PublishDate).HasDefaultValueSql("GETDATE()");

                entity.HasOne(ls => ls.Level)
                      .WithMany()
                      .HasForeignKey(ls => ls.LevelId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(ls => ls.Specialization)
                      .WithMany()
                      .HasForeignKey(ls => ls.SpecializationId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ========== ExamSchedule ==========
            modelBuilder.Entity<ExamSchedule>(entity =>
            {
                entity.Property(es => es.Semester).HasMaxLength(20).IsRequired();
                entity.Property(es => es.AcademicYear).HasMaxLength(20).IsRequired();
                entity.Property(es => es.ImagePath).HasMaxLength(500);
                entity.Property(es => es.PublishDate).HasDefaultValueSql("GETDATE()");
                entity.Property(es => es.IsActive).HasDefaultValue(true);

                entity.HasOne(es => es.Level)
                      .WithMany()
                      .HasForeignKey(es => es.LevelId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(es => es.Specialization)
                      .WithMany()
                      .HasForeignKey(es => es.SpecializationId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
