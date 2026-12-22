using AutoMapper;
using Clinecal_Managment.DTOs.Doctor;
using Clinecal_Managment.Entities;
using Clinecal_Managment.Exceptions;
using Clinecal_Managment.Repositry.Interface;
using Clinecal_Managment.Service.Interface;

namespace Clinecal_Managment.Service.Class
{
    public class DoctorService(IGenaricRepositry<Clinic> clinicRepo, IDoctorRepositry repo, IMapper mapper) : IDoctorService
    {
        private readonly IGenaricRepositry<Clinic> _clinicRepo = clinicRepo;
        private readonly IDoctorRepositry _repo = repo;
        private readonly IMapper _mapper = mapper;

        public async Task<IEnumerable<DoctorDto>> GetAllDoctors(int clinicId, CancellationToken ct)
        {
            await EnsureClinicExists(clinicId, ct);
            var doctors = await _repo.GetAllDoctorsByClinicId(clinicId, ct);
            if (doctors is null)
                throw new NotFoundException("No Doctors At This Clinic");
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto> GetDoctorById(int id, CancellationToken ct)
        {
            var doctor = await _repo.GetDoctorWithClinic(id, ct)
                ?? throw new NotFoundException("No Doctor Found");
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto> CreateDoctor(int clinicId, CreateDoctorDto dto, CancellationToken ct)
        {
            
            await EnsureClinicExists(clinicId, ct);

            if (await _repo.AnyAsync(d => d.Email == dto.Email || d.Phone == dto.Phone,ct))
                throw new ConflictException("This Email Allready Exists");

            var doctor = _mapper.Map<Doctor>(dto);
            doctor.ClinicId = clinicId;

            if (!await _repo.AddAsync(doctor, ct))
                throw new InvalidOperationException("Failed to create doctor");

            return await GetDoctorById(doctor.Id, ct);
        }

        public async Task<bool> UpdateDoctor(int id, UpdateDoctorDto dto, CancellationToken ct)
        {
            var doctor = await FindDoctor(id, ct);
            _mapper.Map(dto, doctor);

            if (!await _repo.UpdateAsync(doctor, ct))
                throw new InvalidOperationException("Failed to update doctor");
            return true;
        }

        public async Task<bool> DeleteDoctor(int id, CancellationToken ct)
        {
            var doctor = await FindDoctor(id, ct);

            if (!await _repo.DeleteAsync(doctor, ct))
                throw new InvalidOperationException("Failed to delete doctor");
            return true;
        }

        private async Task EnsureClinicExists(int clinicId, CancellationToken ct)
        {
            if (!await _clinicRepo.AnyAsync(c => c.Id == clinicId, ct))
                throw new NotFoundException("No Clinic Found");
        }

        private async Task<Doctor> FindDoctor(int id, CancellationToken ct)
            => await _repo.FirstOrDeafultAsync(d => d.Id == id && d.IsDeleted == 0, ct)
               ?? throw new NotFoundException("No Doctor Found");
    }
}