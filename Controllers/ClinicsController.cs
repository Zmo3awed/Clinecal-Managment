using Clinecal_Managment.Service.Interface;
using Clinecal_Managment.DTOs.Clinics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Update.Internal;

namespace Clinecal_Managment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]

    public class ClinicsController : ControllerBase
    {
        private readonly IClinicService _clinicService;

        public ClinicsController(IClinicService clinicService)
        {
            _clinicService = clinicService;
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
            var created = await _clinicService.CreateClinic(dto, ct);
            return created is null ? NotFound() : CreatedAtAction(nameof(GetClinicById), new { created.Id }, created);
        }
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]


        public async Task<IActionResult> UpdateClinic(int id, UpdateClinicDto dto, CancellationToken ct)
            => await _clinicService.UpdateClinic(id, dto, ct) ? NoContent() : NotFound();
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
