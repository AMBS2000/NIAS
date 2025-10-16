using System.ComponentModel.DataAnnotations;

namespace NIAS.Models
{
    // Models/Subject.cs
    public class Subject
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المادة مطلوب")]
        [Display(Name = "اسم المادة")]
        [StringLength(100, ErrorMessage = "اسم المادة يجب ألا يتجاوز 100 حرف")]
        public string Name { get; set; }


        [Display(Name = "المستوى")]
        public int LevelId { get; set; }

        [Display(Name = "مفعل")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public virtual Level? Level { get; set; }
        public virtual ICollection<StudentResult> StudentResults { get; set; } = new List<StudentResult>();

    }

}
