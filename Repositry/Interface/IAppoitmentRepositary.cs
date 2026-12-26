using ClinicManagement.Entities;
using System.Linq.Expressions;
using System.Runtime.InteropServices;

namespace Clinecal_Managment.Repositry.Interface
{
    public interface IAppoitmentRepositary : IGenaricRepositry<Appointment>
    {
     
        //Get All Appoitments By Filter [Doctor id or StartTim]
        Task<IEnumerable<Appointment>> GetAppointmentsAsync( int? doctorId , DateOnly? date,CancellationToken ct = default);
        Task<bool>DoctorAvailbelInThisTimeAsync(int doctorId ,DateTime start,DateTime end ,CancellationToken ct);
        Task<Appointment?> GetAppointmentByIdAsync(int id  ,CancellationToken ct = default);
    }
}
