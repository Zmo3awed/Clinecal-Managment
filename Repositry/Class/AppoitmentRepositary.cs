using Clinecal_Managment.Contexts;
using Clinecal_Managment.Migrations;
using Clinecal_Managment.Repositry.Interface;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Clinecal_Managment.Repositry.Class
{
    public class AppoitmentRepositary : GenaricRrepositry<Appointment>, IAppoitmentRepositary
    {
        private readonly ClinicDbContext _context;

        public AppoitmentRepositary(ClinicDbContext context ) : base( context ) 
        {
            _context = context; 
        }
        public async Task<bool> DoctorAvailbelInThisTimeAsync(int doctorId, DateTime start, DateTime end, CancellationToken ct)
        {
          return await _context.Appointments.AnyAsync
                (a=>a.DoctorId == doctorId 
                &&
                a.StartTime < end 
                && 
                a.EndTime > start
                &&
                a.Status == AppointmentStatus.Scheduled
                && 
                a.IsDeleted == 0

           , ct);
        }

        public async Task<Appointment?> GetAppointmentByIdAsync(int id, CancellationToken ct = default)
        {
            var appoitment = await _context.Appointments
                  .Include(a => a.Patient)
                  .Include(a => a.Doctor)
                  .ThenInclude(d => d.Clinic)
                  .FirstAsync(a=>a.Id == id);
            return appoitment?? null!;
           
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsAsync(int? doctorId , DateOnly? date,CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var result =  _context.Appointments.Include(a => a.Patient)
                  .Include(a => a.Doctor).ThenInclude(d=>d.Clinic).AsNoTracking();
            if (doctorId is not null)
                result = result.Where(a => a.DoctorId == doctorId && a.IsDeleted == 0);
            if (date is not null)
                result = result
                    .Where(a => DateOnly.FromDateTime(a.StartTime.Date) >= date.Value &&
                    DateOnly.FromDateTime(a.EndTime.Date) < date.Value.AddDays(1)
                    && 
                    a.IsDeleted == 0);
                    
            return await result.OrderBy(a => a.StartTime).ToListAsync(ct);


        }
    }
}
