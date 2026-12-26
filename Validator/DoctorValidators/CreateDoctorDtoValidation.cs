using Clinecal_Managment.DTOs.Clinics;
using Clinecal_Managment.DTOs.Doctor;
using Clinecal_Managment.Service.Interface;
using FluentValidation;
using FluentValidation.Results;

namespace Clinecal_Managment.Validator.DoctorValidators
{
    public class CreateDoctorDtoValidation :AbstractValidator<CreateDoctorDto>
    {
        private readonly IClinicService _clinicService;

        public CreateDoctorDtoValidation(IClinicService clinicService) 
    {
            _clinicService = clinicService;


            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(100)
                .WithMessage("Invalid Email Address");
            RuleFor(x => x.Phone).NotEmpty().Length(11)
                .Matches(@"^01[0125][0-9]{8}$")
                .WithMessage("Enter Write Egyption Number");
            RuleFor(x => x.Title).IsInEnum();
            RuleFor(x => x.ClinicId)
                .MustAsync(async (dto, num,ct) =>
                {
                   var clinic = await _clinicService.GetByIdAsync(dto.ClinicId,ct) ;
                    return clinic is null ? false : true ;
                }).WithMessage("Clinic Must be Exists");

        }

  
    }
}
