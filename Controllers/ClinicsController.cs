using Clinecal_Managment.Service.Interface;
using Clinecal_Managment.DTOs.Clinics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Update.Internal;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using FluentValidation.Results;

namespace Clinecal_Managment.Controllers
{

    public class ClinicsController : BaseAPIController
    {
        private readonly IClinicService _clinicService;
        private readonly IValidator<CreateClinicDto> _createValidator;
        private readonly IValidator<UpdateClinicDto> _updateValidator;

        public ClinicsController(IClinicService clinicService 
            , IValidator<CreateClinicDto> CreateValidator 
            , IValidator<UpdateClinicDto> UpdateValidator)
        {
            _clinicService = clinicService;
            _createValidator = CreateValidator;
            _updateValidator = UpdateValidator;
        }


        [HttpGet] // base/api/Clinics 
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAllClinics(CancellationToken ct)
            => Ok(await _clinicService.GetAllAsync(ct));
        [HttpGet("{id:int}")] // use [   Name or the word it self   ]  -- use  {    if you need value or variable   }
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDto>> GetClinicById(int id, CancellationToken ct)
        {
            var clinic = await _clinicService.GetByIdAsync(id, ct);
            return clinic is null ? NotFound() : Ok(clinic);
        }
        [HttpPost]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType( StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]


        public async Task<ActionResult<ClinicDto>> CreateClinic(CreateClinicDto dto, CancellationToken ct)
        {
            var valid = await _createValidator.ValidateAsync(dto,ct);
           
            if (!valid.IsValid)
                return ValidationProblem(GetModelState(valid));
            var created = await _clinicService.CreateClinic(dto, ct);
            return created is null ? NotFound() : CreatedAtAction(nameof(GetClinicById), new { created.Id }, created);
        }
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]


        public async Task<IActionResult> UpdateClinic(int id, UpdateClinicDto dto, CancellationToken ct)
        {

            var valid =await _updateValidator.ValidateAsync(dto, ct);
            if(!valid.IsValid)
                return ValidationProblem(GetModelState(valid));

           return await _clinicService.UpdateClinic(id, dto, ct) ? NoContent() : NotFound();

        }
        [HttpPatch("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStatue(int id , UpdateClinicStatusDto dto ,CancellationToken ct)
            => await _clinicService.ChangeStatusAsync(id, dto, ct) ? NoContent() : NotFound();

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<IActionResult> DeleteClininc (int id ,CancellationToken ct)
            => await _clinicService.DeleteClinic(id,ct) ? NoContent() : NotFound();





    }
}
