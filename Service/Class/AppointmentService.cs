using AutoMapper;
using Clinecal_Managment.Entities;
using Clinecal_Managment.Exceptions;
using Clinecal_Managment.Repositry.Class;
using Clinecal_Managment.Repositry.Interface;
using Clinecal_Managment.Service.Interface;
using ClinicManagement.DTOs.Appointments;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enums;
using Microsoft.IdentityModel.Tokens;
using System.Reflection.Metadata.Ecma335;

namespace Clinecal_Managment.Service.Class
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IMapper _mapper;
        private readonly IAppoitmentRepositary _repo;
        private readonly IGenaricRepositry<Patient> _patientRepo;
        private readonly IDoctorRepositry _doctorRepo;

        public AppointmentService(IMapper mapper , IAppoitmentRepositary repo, IGenaricRepositry<Patient> patientRepo,IDoctorRepositry doctorRepo)
        {
            _mapper = mapper;
            _repo = repo;
            _patientRepo = patientRepo;
            _doctorRepo = doctorRepo;
        }
        public async Task<bool> CanselAppontment(int id, CancellationToken ct)
        {
            var appointment = await _repo.FirstOrDeafultAsync(a => a.Id == id,ct);
            if (appointment == null)
                throw new NotFoundException($"No Appointment By this Id {id}");
            if (appointment.Status != AppointmentStatus.Scheduled)
                throw new ConflictException($"This Appointment is {appointment.Status} So Can not be Canseled");
            appointment.Status = AppointmentStatus.Cancelled;
            return await _repo.UpdateAsync(appointment,ct);
        }

        public async Task<AppointmentDto> CreateAppoinmentAsync(CreateAppointmentDto appointment, CancellationToken ct)
        {
            if(appointment is null)
                throw new ArgumentNullException(nameof(appointment));
            var end = appointment.StartTime.AddMinutes(appointment.DurationMinutes);
            var doctor = await _doctorRepo.GetDoctorWithClinic(appointment.DoctorId, ct);
            if (doctor is null)
                throw new NotFoundException($"Doctor {appointment.DoctorId} Is Not Found");
            if (!doctor.Clinic.IsActive)
                throw new ConflictException($"Clinic {doctor.ClinicId} Is Not Active");
            if(!await _patientRepo.AnyAsync(p=>p.Id == appointment.PatientId,ct))
                throw new NotFoundException("Patient Is Not Found");
            if (await _repo.DoctorAvailbelInThisTimeAsync(appointment.DoctorId, appointment.StartTime, end, ct))
                throw new ConflictException("Doctor Has Appointment In this Time");
            if (await _repo.AnyAsync(a => a.PatientId == appointment.PatientId && a.StartTime.Date == appointment.StartTime.Date && a.Status == AppointmentStatus.Scheduled && a.DoctorId == appointment.DoctorId, ct))
                throw new ConflictException("Patient Has Appointment Allredy With The Same Doctor");
           var model =  _mapper.Map<Appointment>(appointment);
           var result = await _repo.AddAsync(model, ct);
            if (!result)
                throw new Exception("UnExpected Error Try Again Later");

            var appointmentWithDetailes = await _repo.GetAppointmentByIdAsync(model.Id);

            return _mapper.Map<AppointmentDto>(appointmentWithDetailes);
        }

        public async Task<AppointmentDto?> GetAppointmentByIdAsync(int id, CancellationToken ct)
        {
            var appointment = await _repo.GetAppointmentByIdAsync(id, ct);
            if (appointment is null)
                return null;
            return _mapper.Map<AppointmentDto>(appointment) ;
        }

        public async Task<IEnumerable<AppointmentDto>> SearchOnAppointmentsAsync(AppointmentQueryParameters queryParameters, CancellationToken ct )
        {
            
            var result = await _repo.GetAppointmentsAsync(queryParameters.DoctorId,queryParameters.Date, ct);
            return _mapper.Map<IEnumerable<AppointmentDto>>(result);

        }
    }
}
