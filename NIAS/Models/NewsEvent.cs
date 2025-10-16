using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace NIAS.Models
{
    public class NewsEvent
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "العنوان مطلوب")]
        [Display(Name = "العنوان")]
        [StringLength(200)]
        public string Title { get; set; }

        [Display(Name = "المحتوى")]
        public string? FormattedContent { get; set; }

        [Display(Name = "تاريخ النشر")]
        public DateTime PublishDate { get; set; } = DateTime.Now;

        [Display(Name = "النوع")]
        public string Type { get; set; } = "News"; // News or Event

        [Display(Name = "مفعل")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "مسار الصورة")]
        public string? ImagePath { get; set; }

        [NotMapped]
        [Display(Name = "تحميل الصورة")]
        public IFormFile? ImageFile { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
