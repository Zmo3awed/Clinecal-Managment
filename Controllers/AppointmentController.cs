using Clinecal_Managment.Service.Interface;
using ClinicManagement.DTOs.Appointments;
using FluentValidation;

namespace Clinecal_Managment.Controllers
{
    public class AppointmentController : BaseAPIController
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IValidator<CreateAppointmentDto> _validator;

        public AppointmentController(IAppointmentService appointmentService,IValidator<CreateAppointmentDto> validator)
        {
            _appointmentService = appointmentService;
            _validator = validator;
        }

    }
}
