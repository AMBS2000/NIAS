using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace NIAS.Models
{
    public class Banner
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "العنوان مطلوب")]
        [Display(Name = "العنوان")]
        [StringLength(200, ErrorMessage = "العنوان يجب ألا يتجاوز 200 حرف")]
        public string Title { get; set; }

        [Required(ErrorMessage = "الوصف المختصر مطلوب")]
        [Display(Name = "الوصف المختصر")]
        [StringLength(500, ErrorMessage = "الوصف المختصر يجب ألا يتجاوز 500 حرف")]
        public string ShortDescription { get; set; }

        [Display(Name = "صورة البنر")]
        public string? ImagePath { get; set; }

        [Display(Name = "تاريخ النشر")]
        public DateTime PublishDate { get; set; } = DateTime.Now;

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
