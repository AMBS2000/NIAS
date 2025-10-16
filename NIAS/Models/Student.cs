using System.ComponentModel.DataAnnotations;

namespace NIAS.Models
{
    // Models/Student.cs
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم الطالب مطلوب")]
        [Display(Name = "اسم الطالب")]
        [StringLength(100, ErrorMessage = "اسم الطالب يجب ألا يتجاوز 100 حرف")]
        public string Name { get; set; }

        [Required(ErrorMessage = "رقم التسجيل مطلوب")]
        [Display(Name = "رقم التسجيل")]
        [StringLength(20, ErrorMessage = "رقم التسجيل يجب ألا يتجاوز 20 حرف")]
        public string RegistrationNumber { get; set; }

        [Display(Name = "نظام الدراسة")]
        public string StudySystem { get; set; } = "منتظم"; // عن بعد

        [Display(Name = "التخصص")]
        public int SpecializationId { get; set; }

        [Display(Name = "المستوى")]
        public int LevelId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public virtual Specialization? Specialization { get; set; }
        public virtual Level? Level { get; set; }
        public virtual ICollection<StudentResult> StudentResults { get; set; } = new List<StudentResult>();
    }

}
