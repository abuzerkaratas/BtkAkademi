using System.ComponentModel.DataAnnotations;

namespace BtkAkademi.Models
{
    public class Candidate
    {
        [Required(ErrorMessage ="E-mail is required")] // DataAnnotations
        public String? Email { get; set; } = String.Empty;
        [Required(ErrorMessage ="FirstName is required")] // DataAnnotations
        public String? FirstName { get; set; } = String.Empty;
        [Required(ErrorMessage ="LastName is required")] // DataAnnotations
        public String? LastName { get; set; } = String.Empty;
        public String? FullName => $"{FirstName} {LastName?.ToUpper()}"; 
        public int Age { get; set; } = 0;
        public String SelectedCourse { get; set; } = String.Empty;
        public DateTime ApplyAt { get; set; }
        public Candidate()
        {
            ApplyAt = DateTime.Now;
        }

    }
}