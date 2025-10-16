using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace NIAS.Models
{
    // Models/Staff.cs
    public class Staff
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "الاسم مطلوب")]
        [Display(Name = "الاسم")]
        [StringLength(100, ErrorMessage = "الاسم يجب ألا يتجاوز 100 حرف")]
        public string Name { get; set; }

        [Required(ErrorMessage = "المنصب مطلوب")]
        [Display(Name = "المنصب")]
        [StringLength(100, ErrorMessage = "المنصب يجب ألا يتجاوز 100 حرف")]
        public string Position { get; set; }

        [Display(Name = "الوصف المختصر")]
        [StringLength(500, ErrorMessage = "الوصف المختصر يجب ألا يتجاوز 500 حرف")]
        public string? BriefDescription { get; set; }

        [Display(Name = "صورة الموظف")]
        public string? ImagePath { get; set; }

        [Display(Name = "النوع")]
        public string Type { get; set; } = "Teacher"; // Administrative, Teacher, Leadership

        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
        [Display(Name = "البريد الإلكتروني")]
        public string? Email { get; set; }

        [Display(Name = "الهاتف")]
        public string? Phone { get; set; }

        [Display(Name = "المؤهلات")]
        public string? Qualifications { get; set; }

        [Display(Name = "مفعل")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "ترتيب العرض")]
        public int DisplayOrder { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [NotMapped]
        [Display(Name = "تحميل الصورة")]
        public IFormFile? ImageFile { get; set; }
    }
}
