using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace NIAS.Models
{
    public class Galery
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "العنوان مطلوب")]
        [Display(Name = "العنوان")]
        [StringLength(200)]
        public string Title { get; set; }  // مثال: "حفل التخريج"

        [Required(ErrorMessage = "مسار الصورة مطلوب")]
        [Display(Name = "مسار الصورة")]
        public string ImagePath { get; set; } // مثال: رابط الصورة على الإنترنت

        [Display(Name = "عدد المشاهدات")]
        public int Views { get; set; } // مثال: 120

        [Display(Name = "مفعل")]
        public bool IsActive { get; set; } = true; // 1 في قاعدة البيانات يعني true

        public DateTime CreatedAt { get; set; } = DateTime.Now; // GETDATE() في SQL
        public DateTime UpdatedAt { get; set; } = DateTime.Now; // GETDATE() في SQL

        [NotMapped]
        [Display(Name = "تحميل الصورة")]
        public IFormFile? ImageFile { get; set; } // إذا أردنا رفع صورة من المستخدم
    }
}
