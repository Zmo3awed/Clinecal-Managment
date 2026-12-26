using ClinicManagement.DTOs.Appointments;

namespace Clinecal_Managment.Service.Interface
{
    public interface IAppointmentService
    {
        Task<AppointmentDto> CreateAppoinmentAsync(CreateAppointmentDto appointment,CancellationToken ct);
        Task<bool> CanselAppontment(int id , CancellationToken ct);
        Task<IEnumerable<AppointmentDto>> SearchOnAppointmentsAsync(AppointmentQueryParameters queryParameters,CancellationToken ct);
        Task<AppointmentDto?> GetAppointmentByIdAsync(int id, CancellationToken ct);

        
    }
}
