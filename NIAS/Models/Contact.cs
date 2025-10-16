using System;
using System.ComponentModel.DataAnnotations;

namespace NIAS.Models
{
    public class Contact
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "الاسم مطلوب")]
        [Display(Name = "الاسم الكامل")]
        [StringLength(100)]
        public string? Name { get; set; }

        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
        [Display(Name = "البريد الإلكتروني")]
        public string? Email { get; set; }

        [Display(Name = "رقم الهاتف")]
        [Phone(ErrorMessage = "رقم الهاتف غير صحيح")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "الرسالة مطلوبة")]
        [Display(Name = "الرسالة")]
        [StringLength(1000)]
        public string? Message { get; set; }

        [Display(Name = "تاريخ الإرسال")]
        public DateTime SentDate { get; set; } = DateTime.Now;

        [Display(Name = "تم القراءة")]
        public bool IsRead { get; set; } = false;
    }
}
