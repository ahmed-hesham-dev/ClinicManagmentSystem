using ClinicManagmentSystem.DTOs;
using ClinicManagmentSystem.DTOs.DoctorDtos;
using ClinicManagmentSystem.Services.InterFace;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagmentSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController(IDoctorService doctorService) : ControllerBase
    {
        private const string SaveFailedMessage = "Could not save the doctor. Check that the clinic exists and the email and phone are not already used.";

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct = default)
        {
            var doctors = await doctorService.GetAllAsync(ct);
            return Ok(doctors);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> GetById(int id, CancellationToken ct = default)
        {
            var doctor = await doctorService.GetByIDAsync(id, ct);
            if (doctor is null) return NotFound();
            return Ok(doctor);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await doctorService.CreateAsync(dto, ct);
            if (doctor is null) return BadRequest(SaveFailedMessage);
            return CreatedAtAction(nameof(GetById), new { id = doctor.id }, doctor);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var result = await doctorService.UpdateAsync(id, dto, ct);
            if (result is null) return NotFound();
            return result.Value ? NoContent() : BadRequest(SaveFailedMessage);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var result = await doctorService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }
    }
}
