using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw8_s32529.Data;
using PJATK_APBD_Cw8_s32529.DTOs;
using PJATK_APBD_Cw8_s32529.Models;

namespace PJATK_APBD_Cw8_s32529.Services;

public class PatientService(HospitalContext context) : IPatientService
{
    private readonly HospitalContext _context = context;
    
    public async Task<IEnumerable<PatientResponseDto>> GetPatientsAsync(string? search)
    {
        var query = _context.Patients.AsQueryable();
        
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p =>
                EF.Functions.Like(p.FirstName, $"%{search}%") ||
                EF.Functions.Like(p.LastName, $"%{search}%"));
        }

        // bit 1 = Male, 0 = Female
        return await query
            .Select(p => new PatientResponseDto(
                p.Pesel,
                p.FirstName,
                p.LastName,
                p.Age,
                p.Sex ? "Male" : "Female",
                p.Admissions.Select(a => new AdmissionResponseDto(
                    a.Id,
                    a.AdmissionDate,
                    a.DischargeDate,
                    new WardResponseDto(a.Ward.Id, a.Ward.Name, a.Ward.Description)
                )),
                p.BedAssignments.Select(ba => new BedAssignmentResponseDto(
                    ba.Id,
                    ba.From,
                    ba.To,
                    new BedResponseDto(
                        ba.Bed.Id,
                        new BedTypeResponseDto(
                            ba.Bed.BedType.Id,
                            ba.Bed.BedType.Name,
                            ba.Bed.BedType.Description),
                        new RoomResponseDto(
                            ba.Bed.Room.Id,
                            ba.Bed.Room.HasTv,
                            new WardResponseDto(
                                ba.Bed.Room.Ward.Id,
                                ba.Bed.Room.Ward.Name,
                                ba.Bed.Room.Ward.Description))
                    )
                ))
            ))
            .ToListAsync();
    }
    
    public async Task<BedAssignmentResponseDto> AssignBedAsync(string patientPesel, BedAssignmentCreateDto request)
    {
        // Walidacja zakresu dat (To >= From) w BedAssignmentCreateDto

        // Pacjent
        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.Pesel == patientPesel);

        if (patient is null)
        {
            throw new KeyNotFoundException(
                $"Nie znaleziono pacjenta o identyfikatorze PESEL {patientPesel}.");
        }

        // Oddział
        if (!await _context.Wards.AnyAsync(w => w.Name == request.Ward))
        {
            throw new KeyNotFoundException($"Nie znaleziono oddzialu '{request.Ward}'.");
        }

        // Łóżko
        if (!await _context.BedTypes.AnyAsync(t => t.Name == request.BedType))
        {
            throw new KeyNotFoundException($"Nie znaleziono typu lozka '{request.BedType}'.");
        }

        // Łóżka na oddziale
        var bedsQuery = _context.Beds
            .Where(b => b.BedType.Name == request.BedType
                     && b.Room.Ward.Name == request.Ward);

        if (!await bedsQuery.AnyAsync())
        {
            throw new KeyNotFoundException(
                $"W oddziale '{request.Ward}' nie ma zadnego lozka typu '{request.BedType}'.");
        }

        // Wolne łóżka w danym czasie
        // Logika: Lozko jest zajete, gdy istnieje przypisanie nakladajace sie na [From, To) ("To" to inaczej nieskończoność)
        var to = request.To ?? DateTime.MaxValue;

        var bed = await bedsQuery
            .Include(b => b.BedType)
            .Include(b => b.Room).ThenInclude(r => r.Ward)
            .Where(b => !b.BedAssignments.Any(ba =>
                ba.From < to && (ba.To == null || ba.To > request.From)))
            .FirstOrDefaultAsync();

        if (bed is null)
        {
            var toText = request.To.HasValue
                ? request.To.Value.ToString("yyyy-MM-dd HH:mm")
                : "bezterminowo";
            throw new KeyNotFoundException(
                $"Wszystkie lozka typu '{request.BedType}' w oddziale '{request.Ward}' " +
                $"sa zajete w okresie od {request.From:yyyy-MM-dd HH:mm} do {toText}.");
        }
        
        var assignment = new BedAssignment
        {
            PatientPesel = patient.Pesel,
            BedId = bed.Id,
            From = request.From,
            To = request.To
        };

        _context.BedAssignments.Add(assignment);
        await _context.SaveChangesAsync();

        return new BedAssignmentResponseDto(
            assignment.Id,
            assignment.From,
            assignment.To,
            new BedResponseDto(
                bed.Id,
                new BedTypeResponseDto(bed.BedType.Id, bed.BedType.Name, bed.BedType.Description),
                new RoomResponseDto(
                    bed.Room.Id,
                    bed.Room.HasTv,
                    new WardResponseDto(bed.Room.Ward.Id, bed.Room.Ward.Name, bed.Room.Ward.Description))
            )
        );
    }
}
