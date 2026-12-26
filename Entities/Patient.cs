using Clinecal_Managment.Entities.Enums;
using ClinicManagement.Entities;

namespace Clinecal_Managment.Entities
{
    public class Patient : BaseEntity
    {
        public string FullName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? Email { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
    }
}
