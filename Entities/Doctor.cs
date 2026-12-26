using Clinecal_Managment.Entities;
using Clinecal_Managment.Entities.Enums;
using ClinicManagement.Entities;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;

namespace Clinecal_Managment.Entities
{
    public class Doctor  : BaseEntity
    {
        [MaxLength(50)]
        public string FullName { get; set; } = default!;
        [EmailAddress]
        public string Email { get; set; } = default!;
        [Phone]
        public string Phone { get; set; } = default!;
        public int YearsOfExperience { get; set; }
        public Title Title { get; set; } = default!;
        public ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();

        public Clinic Clinic { get; set; } = default!;
        public int ClinicId { get; set; } 

    }
}
