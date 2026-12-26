using Clinecal_Managment.DTOs.Clinics;
using FluentValidation;

namespace Clinecal_Managment.Validators.Clinics
{
    public class CreateClinicDtoValidator : AbstractValidator<CreateClinicDto>
    {
        public CreateClinicDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Speciality).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Location).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Phone)
                .NotEmpty()
                .Matches(@"^\+?[0-9]{7,15}$")
                .WithMessage("Phone must be 7 to 15 digits, optionally starting with +.");
        }
    }
}
