using ClinicManagmentSystem.DTOs;
using ClinicManagmentSystem.Entities;
using ClinicManagmentSystem.Services.Classes;
using ClinicManagmentSystem.Services.InterFace;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagmentSystem.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ClinicsController(IClinicService clinicService) : ControllerBase
    {

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct = default)
        {
            var clinics = await clinicService.GetAllAsync(ct);
            return Ok(clinics); // 200 => OK
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct = default)
        {
            var clinic = await clinicService.GetByIDlAsync(id, ct);
            if (clinic is null) return NotFound(); // 404
            return Ok(clinic); // 200 => OK
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CreateClinicDto>> Create(CreateClinicDto createClinicDto, CancellationToken ct = default)
        {
            var result = await clinicService.CreateClinicAsync(createClinicDto, ct);
            if (result is null) return NotFound(); // 404
            return CreatedAtAction("GetById" , new {id = result.id} , result); // 201

        }

        [HttpPut(template: "{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var result = await clinicService.UpdateAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id ,CancellationToken ct = default)
        {
            var result = await clinicService.DeleteAsync(id,ct);
            return result ? NoContent() : NotFound();
        }

        [HttpPatch(template: "{id:int}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, ChangeStatusDto dto, CancellationToken ct = default)
        {
            var result = await clinicService.ChangeStatusAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }
    }
}
