using AutoMapper;
using Clinecal_Managment.DTOs.Clinics;
using Clinecal_Managment.DTOs.Doctor;
using Clinecal_Managment.DTOs.Patients;
using Clinecal_Managment.Entities;
using ClinicManagement.DTOs.Appointments;
using ClinicManagement.Entities;

namespace Clinecal_Managment.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapClinics();
            MapDoctors();
            MapPatients();
            MapAppointment();
        }
        private void MapClinics()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();


        }
        private void MapDoctors()
        {
            CreateMap<Doctor, DoctorDto>()
                .ForMember(dest => dest.ClinicName, o => o.MapFrom(d => d.Clinic.Name))
                .ForMember(dest => dest.Title, o => o.MapFrom(d => d.Title.ToString()));

            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
        }
        private void MapPatients()
        {
            CreateMap<Patient, PatientDto>();
            CreateMap<CreatePatientDto, Patient>();
            CreateMap<UpdatePatientDto, Patient>();
        }
        private void MapAppointment() 
        {
            CreateMap<Appointment, AppointmentDto>()
                .ForMember(dest => dest.ClinicName, o => o.MapFrom(a => a.Doctor.Clinic.Name))
                .ForMember(dest => dest.PatientName, o => o.MapFrom(a => a.Patient.FullName))
                .ForMember(dest => dest.DoctorName, o => o.MapFrom(a => a.Doctor.FullName));

            CreateMap<CreateAppointmentDto, Appointment>()
                .ForMember(dest => dest.EndTime, o => o.MapFrom(a => a.StartTime.AddMinutes(a.DurationMinutes)));

                

        }
    }
}
