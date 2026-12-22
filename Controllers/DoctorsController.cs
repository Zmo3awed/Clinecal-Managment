using Clinecal_Managment.DTOs.Doctor;
using Clinecal_Managment.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Clinecal_Managment.Controllers
{
    [ApiController]
    [Route("api")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public class DoctorsController(IDoctorService doctorService) : ControllerBase
    {
        private readonly IDoctorService _doctorService = doctorService;

        [HttpGet("clinics/{clinicId:int}/doctors")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetDoctors(int clinicId, CancellationToken ct)
            => Ok(await _doctorService.GetAllDoctors(clinicId, ct));

        [HttpGet("doctors/{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> GetDoctor(int id, CancellationToken ct)
            => Ok(await _doctorService.GetDoctorById(id, ct));

        [HttpPost("clinics/{clinicId:int}/doctors")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> CreateDoctor(int clinicId, CreateDoctorDto dto, CancellationToken ct)
        {
            var doctor = await _doctorService.CreateDoctor(clinicId, dto, ct);
            return CreatedAtAction(nameof(GetDoctor), new { id = doctor.Id }, doctor);
        }

        [HttpPut("doctors/{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateDoctor(int id, UpdateDoctorDto dto, CancellationToken ct)
        {
            await _doctorService.UpdateDoctor(id, dto, ct);
            return NoContent();
        }

        [HttpDelete("doctors/{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteDoctor(int id, CancellationToken ct)
        {
            await _doctorService.DeleteDoctor(id, ct);
            return NoContent();
        }
    }
}