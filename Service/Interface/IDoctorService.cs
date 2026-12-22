using Clinecal_Managment.DTOs.Doctor;

namespace Clinecal_Managment.Service.Interface
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDto>> GetAllDoctors(int clinicId, CancellationToken ct);
        Task<DoctorDto> GetDoctorById(int id, CancellationToken ct);
        Task<DoctorDto> CreateDoctor(int clinicId, CreateDoctorDto dto, CancellationToken ct);
        Task<bool> UpdateDoctor(int id, UpdateDoctorDto dto, CancellationToken ct);
        Task<bool> DeleteDoctor(int id, CancellationToken ct);
    }
}