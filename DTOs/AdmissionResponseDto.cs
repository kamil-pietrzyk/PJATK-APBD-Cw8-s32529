namespace PJATK_APBD_Cw8_s32529.DTOs;

public record AdmissionResponseDto(
    int Id,
    DateTime AdmissionDate,
    DateTime? DischargeDate,
    WardResponseDto Ward
    );