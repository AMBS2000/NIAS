using System.ComponentModel.DataAnnotations;

namespace NIAS.Models
{
    // Models/Level.cs
    public class Level
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المستوى مطلوب")]
        [Display(Name = "اسم المستوى")]
        [StringLength(50, ErrorMessage = "اسم المستوى يجب ألا يتجاوز 50 حرف")]
        public string Name { get; set; }

        [Display(Name = "التخصص")]
        public int SpecializationId { get; set; }

        [Display(Name = "مفعل")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public virtual Specialization? Specialization { get; set; }
        public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
