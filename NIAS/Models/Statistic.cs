using System.ComponentModel.DataAnnotations;

namespace NIAS.Models
{
    public class Statistic
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "إجمالي الخريجين")]
        public int TotalGraduates { get; set; }

        [Display(Name = "إجمالي البرامج التدريبية")]
        public int TotalPrograms { get; set; }

        [Display(Name = "عدد الشراكات")]
        public int TotalPartnerships { get; set; }

        [Display(Name = "عدد الجوائز")]
        public int TotalAwards { get; set; }

        [Display(Name = "آخر تحديث")]
        public DateTime LastUpdate { get; set; } = DateTime.Now;

        [Display(Name = "تاريخ الإنشاء")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
