using Clinecal_Managment.Contexts;
using Clinecal_Managment.Entities;
using Clinecal_Managment.Repositry.Interface;
using Microsoft.EntityFrameworkCore;

namespace Clinecal_Managment.Repositry.Class
{
    public class DoctorRepositry(ClinicDbContext context)
        : GenaricRrepositry<Doctor>(context), IDoctorRepositry
    {
        private readonly ClinicDbContext _context = context;

        public async Task<IEnumerable<Doctor>> GetAllDoctorsByClinicId(int clinicId, CancellationToken ct)
            => await _context.Doctor
                .AsNoTracking()
                .Include(x => x.Clinic)
                .Where(x => x.ClinicId == clinicId && x.IsDeleted == 0)
                .ToListAsync(ct);

        public Task<Doctor?> GetDoctorWithClinic(int id, CancellationToken ct)
            => _context.Doctor
                .AsNoTracking()
                .Include(x => x.Clinic)
                .FirstOrDefaultAsync(x => x.Id == id && x.IsDeleted == 0, ct);
    }
}