// Models/StudentResultViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace NIAS.Models
{
    public class StudentResultViewModel
    {
        public Student Student { get; set; }
        public List<StudentResult> Results { get; set; }
        public string Semester { get; set; }
        public string AcademicYear { get; set; }
        public decimal Average { get; set; }
        public int TotalSubjects { get; set; }
        public int PassedSubjects { get; set; }
        public int FailedSubjects { get; set; }
        public string OverallStatus { get; set; }
    }

    public class ResultInquiryRequest
    {
        [Required(ErrorMessage = "رقم القيد مطلوب")]
        [Display(Name = "رقم القيد")]
        public string RegistrationNumber { get; set; }

        [Required(ErrorMessage = "التخصص مطلوب")]
        [Display(Name = "التخصص")]
        public int SpecializationId { get; set; }

    }
}