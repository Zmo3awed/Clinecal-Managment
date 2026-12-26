using Clinecal_Managment.DTOs.Doctor;
using Clinecal_Managment.Service.Class;
using Clinecal_Managment.Service.Interface;
using Clinecal_Managment.Validator.DoctorValidators;
using Clinecal_Managment.Validators.Doctor;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Clinecal_Managment.Controllers
{

    public class DoctorsController : BaseAPIController
    {
        private readonly IDoctorService _doctorService ;
        private readonly IValidator<CreateDoctorDto> _createValidator;
        private readonly IValidator<UpdateDoctorDto>  _updateValidator;

        public DoctorsController(IDoctorService doctorService,
            IValidator<CreateDoctorDto> createValidator,
            IValidator<UpdateDoctorDto>updateValidator)
        {
            _doctorService = doctorService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetDoctors(CancellationToken ct)
            => Ok(await _doctorService.GetAllDoctors( ct));

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> GetDoctor(int id, CancellationToken ct)
            => Ok(await _doctorService.GetDoctorById(id, ct));

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> CreateDoctor(CreateDoctorDto dto, CancellationToken ct)
        {
            var valid = await _createValidator.ValidateAsync(dto, ct);
            if (!valid.IsValid)
                return ValidationProblem(GetModelState(valid));
            var doctor = await _doctorService.CreateDoctor( dto, ct);
            return CreatedAtAction(nameof(GetDoctor), new { id = doctor.Id }, doctor);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateDoctor(int id, UpdateDoctorDto dto, CancellationToken ct)
        {
            var valid = await _updateValidator.ValidateAsync(dto, ct);
            if (!valid.IsValid)
                return ValidationProblem(GetModelState(valid));

            await _doctorService.UpdateDoctor(id, dto, ct);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteDoctor(int id, CancellationToken ct)
        {
            await _doctorService.DeleteDoctor(id, ct);
            return NoContent();
        }
    }
}