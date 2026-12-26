using Clinecal_Managment.DTOs.Patients;
using FluentValidation;

namespace Clinecal_Managment.Validators.Patients
{
    public class UpdatePatientDtoValidator : AbstractValidator<UpdatePatientDto>
    {
        public UpdatePatientDtoValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Phone)
                .NotEmpty()
                .Matches(@"^\+?[0-9]{7,15}$")
                .WithMessage("Phone must be 7 to 15 digits, optionally starting with +.");
            RuleFor(x => x.Email)
                .EmailAddress()
                .MaximumLength(100)
                .When(x => !string.IsNullOrWhiteSpace(x.Email));
            RuleFor(x => x.DateOfBirth)
                .NotEmpty()
                .Must(d => d <= DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("Date of birth cannot be in the future.")
                .Must(d => d >= DateOnly.FromDateTime(DateTime.Today.AddYears(-120)))
                .WithMessage("Date of birth cannot be more than 120 years ago.");
            RuleFor(x => x.Gender).IsInEnum();
        }
    }
}
