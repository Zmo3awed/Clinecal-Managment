using Clinecal_Managment.Entities;

namespace Clinecal_Managment.Repositry.Interface
{
    public interface IDoctorRepositry : IGenaricRepositry<Doctor>
    {
        Task<IEnumerable<Doctor>> GetAllDoctorsByClinicId(int clinicId, CancellationToken ct);
        Task<Doctor?> GetDoctorWithClinic(int id, CancellationToken ct);
    }
}