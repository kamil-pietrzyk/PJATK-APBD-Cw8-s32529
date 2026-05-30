namespace PJATK_APBD_Cw8_s32529.DTOs;

public record BedAssignmentResponseDto (
    int Id,
    DateTime From,
    DateTime? To,
    BedResponseDto Bed
    );