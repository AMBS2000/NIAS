using System.ComponentModel.DataAnnotations;

namespace NIAS.Models
{
    // Models/Semester.cs
    public class Semester
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم الفصل مطلوب")]
        [Display(Name = "اسم الفصل")]
        [StringLength(50, ErrorMessage = "اسم الفصل يجب ألا يتجاوز 50 حرف")]
        public string Name { get; set; }

        [Display(Name = "مفعل")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

}
