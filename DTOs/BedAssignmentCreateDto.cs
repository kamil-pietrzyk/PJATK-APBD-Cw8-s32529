using System.ComponentModel.DataAnnotations;

namespace PJATK_APBD_Cw8_s32529.DTOs;

public class BedAssignmentCreateDto : IValidatableObject
{
    [Required(ErrorMessage = "Pole 'from' jest wymagane.")]
    public DateTime From { get; set; }
    
    public DateTime? To { get; set; }

    [Required(ErrorMessage = "Pole 'bedType' jest wymagane.")]
    [MaxLength(300, ErrorMessage = "Pole 'bedType' moze miec maksymalnie 300 znakow.")]
    public string BedType { get; set; } = string.Empty;

    [Required(ErrorMessage = "Pole 'ward' jest wymagane.")]
    [MaxLength(300, ErrorMessage = "Pole 'ward' moze miec maksymalnie 300 znakow.")]
    public string Ward { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (To.HasValue && To.Value < From)
        {
            yield return new ValidationResult(
                "Data 'to' nie moze byc wczesniejsza niz data 'from'.",
                new[] { nameof(To), nameof(From) });
        }
    }
}
