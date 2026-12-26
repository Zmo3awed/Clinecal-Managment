using AutoMapper;
using Clinecal_Managment.Entities;
using Clinecal_Managment.Exceptions;
using Clinecal_Managment.Repositry.Interface;
using Clinecal_Managment.Service.Interface;
using Clinecal_Managment.DTOs.Clinics;
using Microsoft.Data.SqlClient;

namespace Clinecal_Managment.Service.Class
{
    public class ClinicService : IClinicService
    {
        private readonly IGenaricRepositry<Clinic> _repo;
        private readonly IMapper _mapper;

        public ClinicService(IGenaricRepositry<Clinic> repo , IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto updateClinicStatus, CancellationToken ct)
        {

            var clinic = await _repo.FirstOrDeafultAsync(c => c.Id == id && c.IsDeleted == 0, ct);
            if(clinic == null)
                throw new NotFoundException("Can not Find This Clinic");
            clinic.IsActive = !updateClinicStatus.IsActive;
            return await _repo.UpdateAsync(clinic, ct);



        }

        public async Task<ClinicDto> CreateClinic(CreateClinicDto clinic, CancellationToken ct)
        {
            var IsThereSameClinic = await _repo.AnyAsync(c=>c.Name == clinic.Name, ct);
            if (IsThereSameClinic)
                throw new ConflictException("There is Clinic With this name alredy");
            var entity = _mapper.Map<Clinic>(clinic);
            var added = await _repo.AddAsync(entity, ct);
            if (!added)
                throw new Exception("Some thing Wrong Happin Try Again Later");

            return _mapper.Map<ClinicDto>(entity);
     

        }

        public async Task<bool> DeleteClinic(int id, CancellationToken ct)
        {
            var clinic = await _repo.FirstOrDeafultAsync(c => c.Id == id && c.IsDeleted == 0, ct);
            if (clinic == null)
                throw new NotFoundException("Can not Find This Clinic");
            return await _repo.DeleteAsync(clinic, ct);
        }

        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct)
        {
            var clinics =  await _repo.GetAllAsync(ct);
            var clinicsDto = _mapper.Map<IEnumerable<ClinicDto>>(clinics);
            return clinicsDto;
        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
           var clinic =  await _repo.FirstOrDeafultAsync(m => m.Id == id && m.IsDeleted == 0 , ct);
            if (clinic == null) throw new NotFoundException("Can not Find This Clinic");
            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> UpdateClinic(int id, UpdateClinicDto updateClinic, CancellationToken ct)
        {
            var clinic = await _repo.FirstOrDeafultAsync(c=>c.Id == id && c.IsDeleted == 0, ct);
            if(clinic == null)
                throw new NotFoundException("Can not Find This Clinic");

            _mapper.Map(updateClinic,clinic);
            clinic.UpdatedAt = DateTime.Now;


            return await _repo.UpdateAsync(clinic,ct) ;

        }
    }
}
