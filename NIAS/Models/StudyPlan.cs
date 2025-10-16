using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace NIAS.Models
{
    // Models/StudyPlan.cs
    public class StudyPlan
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "السنة الأكاديمية مطلوبة")]
        [Display(Name = "السنة الأكاديمية")]
        [StringLength(20, ErrorMessage = "السنة الأكاديمية يجب ألا تتجاوز 20 حرف")]
        public string AcademicYear { get; set; }

        [Display(Name = "صورة الخطة")]
        public string? ImagePath { get; set; }

        [Display(Name = "تاريخ النشر")]
        public DateTime PublishDate { get; set; } = DateTime.Now;

        [Display(Name = "مفعل")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [NotMapped]
        [Display(Name = "تحميل الصورة")]
        public IFormFile? ImageFile { get; set; }

    }
}
