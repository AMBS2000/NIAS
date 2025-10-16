using System.ComponentModel.DataAnnotations;
using System.Reflection.Emit;

namespace NIAS.Models
{
    // Models/Specialization.cs
    public class Specialization
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم التخصص مطلوب")]
        [Display(Name = "اسم التخصص")]
        [StringLength(100, ErrorMessage = "اسم التخصص يجب ألا يتجاوز 100 حرف")]
        public string Name { get; set; }

        [Display(Name = "مفعل")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<Level> Levels { get; set; } = new List<Level>();
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    }

}
