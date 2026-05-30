using PJATK_APBD_Cw8_s32529.DTOs;

namespace PJATK_APBD_Cw8_s32529.Services;

public interface IPatientService
{
    Task<IEnumerable<PatientResponseDto>> GetPatientsAsync(string? search);
    Task<BedAssignmentResponseDto> AssignBedAsync(string patientPesel, BedAssignmentCreateDto request);
}
