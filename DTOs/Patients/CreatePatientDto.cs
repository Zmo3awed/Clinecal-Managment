using Clinecal_Managment.Entities.Enums;

namespace Clinecal_Managment.DTOs.Patients
{
    public class CreatePatientDto
    {
        public string FullName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? Email { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; } 
    }
}
