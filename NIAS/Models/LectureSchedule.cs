using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace NIAS.Models
{
    // Models/LectureSchedule.cs
    public class LectureSchedule
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "صورة الجدول")]
        public string? ImagePath { get; set; }

        [Required(ErrorMessage = "الفصل الدراسي مطلوب")]
        [Display(Name = "الفصل الدراسي")]
        [StringLength(20, ErrorMessage = "الفصل الدراسي يجب ألا يتجاوز 20 حرف")]
        public string Semester { get; set; }

        [Required(ErrorMessage = "السنة الأكاديمية مطلوبة")]
        [Display(Name = "السنة الأكاديمية")]
        [StringLength(20, ErrorMessage = "السنة الأكاديمية يجب ألا تتجاوز 20 حرف")]
        public string AcademicYear { get; set; }

        [Display(Name = "المستوى")]
        public int LevelId { get; set; }

        [Display(Name = "التخصص")]
        public int SpecializationId { get; set; }

        [Display(Name = "تاريخ النشر")]
        public DateTime PublishDate { get; set; } = DateTime.Now;

        [Display(Name = "مفعل")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [NotMapped]
        [Display(Name = "تحميل الصورة")]
        public IFormFile? ImageFile { get; set; }

        public virtual Level? Level { get; set; }
        public virtual Specialization? Specialization { get; set; }
    }
}
