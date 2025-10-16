using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace NIAS.Models
{
    // Models/Handout.cs
    public class Handout
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم الملزمة مطلوب")]
        [Display(Name = "اسم الملزمة")]
        [StringLength(200, ErrorMessage = "اسم الملزمة يجب ألا يتجاوز 200 حرف")]
        public string Name { get; set; }

        [Required(ErrorMessage = "مسار الملف مطلوب")]
        [Display(Name = "مسار الملف")]
        public string FilePath { get; set; }


        [Display(Name = "تاريخ النشر")]
        public DateTime PublishDate { get; set; } = DateTime.Now;

        [Display(Name = "مفعل")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [NotMapped]
        [Display(Name = "تحميل الملف")]
        public IFormFile? HandoutFile { get; set; }

    }

}
