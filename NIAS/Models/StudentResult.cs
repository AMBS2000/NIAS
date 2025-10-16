using System.ComponentModel.DataAnnotations;

namespace NIAS.Models
{
    // Models/StudentResult.cs
    public class StudentResult
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "الطالب")]
        public int StudentId { get; set; }

        [Display(Name = "المادة")]
        public int SubjectId { get; set; }

        [Display(Name = "الدرجة")]
        [Range(0, 100, ErrorMessage = "الدرجة يجب أن تكون بين 0 و 100")]
        public decimal Grade { get; set; }

        [Display(Name = "التقدير")]
        [StringLength(10, ErrorMessage = "التقدير يجب ألا تتجاوز 10 أحرف")]
        public string? GradePoint { get; set; }

        [Required(ErrorMessage = "الفصل الدراسي مطلوب")]
        [Display(Name = "الفصل الدراسي")]
        [StringLength(20, ErrorMessage = "الفصل الدراسي يجب ألا يتجاوز 20 حرف")]
        public string Semester { get; set; }

        [Required(ErrorMessage = "السنة الأكاديمية مطلوبة")]
        [Display(Name = "السنة الأكاديمية")]
        [StringLength(20, ErrorMessage = "السنة الأكاديمية يجب ألا تتجاوز 20 حرف")]
        public string AcademicYear { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public virtual Student? Student { get; set; }
        public virtual Subject? Subject { get; set; }

    }
}
