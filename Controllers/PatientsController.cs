using Clinecal_Managment.DTOs.Patients;
using Clinecal_Managment.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Clinecal_Managment.Controllers
{

    public class PatientsController : BaseAPIController
    {
        private readonly IPatientService _patientService;
        private readonly IValidator<CreatePatientDto> _createValidator;
        private readonly IValidator<UpdatePatientDto> _updateValidator;

        public PatientsController(IPatientService patientService ,
            IValidator<CreatePatientDto> createValidator , 
            IValidator<UpdatePatientDto> updateValidator)
        {
            _patientService = patientService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        //GET : BaseUrl/api/Patients
        public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll(CancellationToken ct)
            => Ok(await _patientService.GetAllAsync(ct));
        
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //GET : BaseUrl/api/Patients/id
        public async Task<ActionResult<PatientDto>> GetById(int id , CancellationToken ct)
        {
            var patient = await _patientService.GetByIdAsync(id, ct);
            return patient is null ? NotFound() : Ok(patient);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails),StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails),StatusCodes.Status409Conflict)]
        //POST : BaseUrl/api/Patients
        public async Task<ActionResult<PatientDto>> Create(CreatePatientDto dto , CancellationToken ct)
        {
            var valid = await _createValidator.ValidateAsync(dto, ct);
            if (!valid.IsValid)
                return ValidationProblem(GetModelState(valid));

            var patient = await _patientService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        //PUT : BaseUrl/api/Patients/id
        public async Task<IActionResult> Update(int id , UpdatePatientDto dto , CancellationToken ct)
        {
            var valid = await _updateValidator.ValidateAsync(dto, ct);
            if (!valid.IsValid)
                return ValidationProblem(GetModelState(valid));

            return await _patientService.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //DELETE : BaseUrl/api/Patients/id
        public async Task<IActionResult> Delete(int id , CancellationToken ct)
        {
            return await _patientService.DeleteAsync(id,ct) ? NoContent() : NotFound();
        }
    }
}
