using Clinecal_Managment.DTOs.Clinics;
using System.Collections;

namespace Clinecal_Managment.Service.Interface
{
    public interface IClinicService
    {
        public Task<IEnumerable<ClinicDto>>GetAllAsync(CancellationToken ct);
        public Task<ClinicDto> CreateClinic(CreateClinicDto clinic, CancellationToken ct);
        public Task<bool> UpdateClinic(int id,UpdateClinicDto updateClinic, CancellationToken ct);
        public Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default);
        public Task<bool> DeleteClinic(int id, CancellationToken ct);
        public Task<bool> ChangeStatusAsync(int id , UpdateClinicStatusDto updateClinicStatus, CancellationToken ct);
    }
}
