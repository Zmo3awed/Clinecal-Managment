using Clinecal_Managment.Entities;
using Clinecal_Managment.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace Clinecal_Managment.DTOs.Doctor
{
    public class DoctorDto
    {
        public int Id { get; set; }
        [MaxLength(50)]
        public string FullName { get; set; } = default!;
        [EmailAddress]
        public string Email { get; set; } = default!;
        [Phone]
        public string Phone { get; set; } = default!;
        public int YearsOfExperience { get; set; }
        public string Title { get; set; } = default!;
        public string ClinicName { get; set; } = default!;
        public int clinicId { get; set; }
    }
}
