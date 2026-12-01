using System.ComponentModel.DataAnnotations;

namespace NuviaApi.Modules.Hogares.DTOs;

public class HogarDto : IValidatableObject
{
    [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true)]
    public required decimal Presupuesto { get; set; }

    [Required]
    public required List<string> Restricciones { get; set; }

    [Range(1, int.MaxValue)]
    public required int TamanoHogar { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (decimal.Round(Presupuesto, 2) != Presupuesto)
        {
            yield return new ValidationResult(
                "El presupuesto admite como máximo dos decimales.", [nameof(Presupuesto)]);
        }

        if (Restricciones is not null && Restricciones.Any(string.IsNullOrWhiteSpace))
        {
            yield return new ValidationResult(
                "Las restricciones no pueden contener textos vacíos.", [nameof(Restricciones)]);
        }
    }
}
