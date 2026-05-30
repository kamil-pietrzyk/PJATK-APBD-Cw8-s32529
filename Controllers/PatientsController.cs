using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw8_s32529.DTOs;
using PJATK_APBD_Cw8_s32529.Services;

namespace PJATK_APBD_Cw8_s32529.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController(IPatientService service) : ControllerBase
{
    private readonly IPatientService _service = service;
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PatientResponseDto>>> GetPatients([FromQuery] string? search)
        => Ok(await _service.GetPatientsAsync(search));
    
    [HttpPost("{id}/bedassignments")]   // Sprawdzanie PESELu, brak potrzeby ograniczania (nie ma klucza int w bazie).
    public async Task<ActionResult<BedAssignmentResponseDto>> AssignBed(string id, [FromBody] BedAssignmentCreateDto request)
    {
        try
        {
            var result = await _service.AssignBedAsync(id, request);
            return Created($"/api/patients/{id}/bedassignments/{result.Id}", result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
