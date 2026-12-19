using ClinicManagmentSystem.Entities;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagmentSystem.DTOs
{
    public class UpdateDoctorDto
    {
        [Required(ErrorMessage = "Full name is required")]
        [MaxLength(100)]
        public string FullName { get; set; } = null!;

        [Required]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        [MaxLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; } = null!;

        [Required]
        [EnumDataType(typeof(DoctorTitle))]
        public DoctorTitle? Title { get; set; }

        [Range(0, 60)]
        public int YearsOfExperience { get; set; }

        [Range(1, int.MaxValue)]
        public int ClinicId { get; set; }
    }
}
