using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoctorAppointApp.Models
{
    [Table("Doctors")]
    public class Doctor
    {
        [Key]
        public int DoctorId { get; set; }

        [Required]
        public string? Name { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal FeesPerHour { get; set; }

        [Required(ErrorMessage = "Mobile number is required")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10-digit mobile number starting with 6-9")]
        [StringLength(10, ErrorMessage = "Mobile number must be exactly 10 digits", MinimumLength = 10)]
        public string? MobileNumber { get; set; }

        [Required]
        public int Experience { get; set; }

        [Required]
        public string? Speciality { get; set; }

        [Required]
        public string? Code { get; set; }
    }
}
