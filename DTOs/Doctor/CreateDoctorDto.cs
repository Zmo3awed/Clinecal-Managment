using System.ComponentModel.DataAnnotations;

namespace Clinecal_Managment.DTOs.Doctor
{
    public class CreateDoctorDto
    {
        [MaxLength(50)]
        public string FullName { get; set; } = default!;
        [EmailAddress]
        public string Email { get; set; } = default!;
        [Phone]
        public string Phone { get; set; } = default!;
        public int YearsOfExperience { get; set; }
        public string Title { get; set; } = default!;
        public int ClinicId { get; set; }
    }
}
