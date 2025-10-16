using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace NIAS.Models
{
    // Models/Library.cs
    public class Library
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "الاسم مطلوب")]
        [Display(Name = "الاسم")]
        [StringLength(200, ErrorMessage = "الاسم يجب ألا يتجاوز 200 حرف")]
        public string Name { get; set; }

        [Display(Name = "الوصف")]
        [StringLength(500, ErrorMessage = "الوصف يجب ألا يتجاوز 500 حرف")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "مسار الملف مطلوب")]
        [Display(Name = "مسار الملف")]
        public string FilePath { get; set; }

        [Display(Name = "صورة الغلاف")]
        public string? CoverImage { get; set; }

        [Required(ErrorMessage = "نوع الملف مطلوب")]
        [Display(Name = "نوع الملف")]
        public string FileType { get; set; } // Book, Handout, Research, ExamSamples, Reference

        [Display(Name = "التخصص")]
        public int? SpecializationId { get; set; }

        [Display(Name = "تاريخ النشر")]
        public DateTime PublishDate { get; set; } = DateTime.Now;

        [Display(Name = "مفعل")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [NotMapped]
        [Display(Name = "تحميل الملف")]
        public IFormFile? LibraryFile { get; set; }

        [NotMapped]
        [Display(Name = "تحميل صورة الغلاف")]
        public IFormFile? CoverImageFile { get; set; }

        public virtual Specialization? Specialization { get; set; }
    }
}
