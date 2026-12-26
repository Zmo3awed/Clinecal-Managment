using Clinecal_Managment.DTOs.Doctor;
using FluentValidation;

namespace Clinecal_Managment.Validators.Doctor
{
    public class UpdateDoctorDtoValidator : AbstractValidator<UpdateDoctorDto>
    {
        public UpdateDoctorDtoValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(100);
            RuleFor(x => x.Phone)
                .NotEmpty()
                .Matches(@"^\+?[0-9]{7,15}$")
                .WithMessage("Phone must be 7 to 15 digits, optionally starting with +.");
            RuleFor(x => x.YearsOfExperience).InclusiveBetween(0, 60);
            RuleFor(x => x.Title).NotEmpty().IsInEnum();
            RuleFor(x => x.clinicId).GreaterThan(0);
        }
    }
}
