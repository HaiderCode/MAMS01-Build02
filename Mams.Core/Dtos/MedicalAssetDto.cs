// MedicalAssetDto.cs

using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Dtos;

// Base dto
public record MedicalAssetBaseDto : IValidatableObject
{
    [Required, StringLength(255, MinimumLength = 6)]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Barcode cannot start with whitespace.")]
    public string Barcode { get; set; } = string.Empty;

    [Required, StringLength(255)]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Medical Asset Name cannot start with whitespace.")]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(255), Display(Name = "Serial Number")]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Serial Number cannot start with whitespace.")]
    public string SerialNumber { get; set; } = string.Empty;

    [Required, StringLength(255), Display(Name = "Part Number")]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Part Number cannot start with whitespace.")]
    public string PartNumber { get; set; } = string.Empty;

    [Required, StringLength(255)]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Brand cannot start with whitespace.")]
    public string Brand { get; set; } = string.Empty;

    [Required, StringLength(255)]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Model cannot start with whitespace.")]
    public string Model { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Type { get; set; }

    [StringLength(255)]
    public string? Manufacturer { get; set; }

    [StringLength(255), Display(Name = "Manufacturer Country")]
    public string? ManufacturerCountry { get; set; }

    [DataType(DataType.Date), Display(Name = "Manufacturer Date")]
    public DateTime? ManufacturerDate { get; set; }

    [StringLength(1000), DataType(DataType.MultilineText)]
    public string? Description { get; set; }

    [Required, StringLength(100)]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Kind cannot start with whitespace.")]
    public string Kind { get; set; } = string.Empty;

    [Required, StringLength(100)]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Category cannot start with whitespace.")]
    public string Category { get; set; } = string.Empty;

    [Required, StringLength(100), Display(Name = "Risk Level")]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Risk Level cannot start with whitespace.")]
    public string RiskLevel { get; set; } = string.Empty;

    [Required, DataType(DataType.Date), Display(Name = "Purchase Date")]
    public DateTime PurchaseDate { get; set; }

    [Required, DataType(DataType.Date), Display(Name = "Installation Date")]
    public DateTime InstallationDate { get; set; }

    [Required, DataType(DataType.Date), Display(Name = "Commission Date")]
    public DateTime CommissionDate { get; set; }

    [Required, Range(1, 30, ErrorMessage = "Select number between 1 and 30"), Display(Name = "Life Span")]
    public int LifeSpan { get; set; } = 1;

    [Required, StringLength(100)]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Status cannot start with whitespace.")]
    public string Status { get; set; } = string.Empty;

    [Required, DataType(DataType.Currency), Display(Name = "Purchase Cost ($)")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Purchase Cost must be non-negative.")]
    public decimal PurchaseCost { get; set; }

    [StringLength(255), Display(Name = "Regulatory Certificate Number")]
    public string? RegulatoryCertificateNumber { get; set; }

    [StringLength(2000), DataType(DataType.MultilineText)]
    public string? Note { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (InstallationDate < PurchaseDate)
        {
            yield return new ValidationResult("Installation Date cannot be earlier than Purchase Date.",
                [nameof(InstallationDate)]);
        }
        if (CommissionDate < InstallationDate)
        {
            yield return new ValidationResult("Commission Date cannot be earlier than Installation Date.",
            [nameof(CommissionDate)]);
        }
    }
}

// Create DTO
public sealed record MedicalAssetCreateDto : MedicalAssetBaseDto
{
}

// Update DTO
public sealed record MedicalAssetUpdateDto : MedicalAssetBaseDto
{
    [Required]
    public int Id { get; set; }
}

// Read DTO
public sealed record MedicalAssetReadDto
{
    public int Id { get; init; }
    public string Barcode { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string SerialNumber { get; init; } = string.Empty;
    public string PartNumber { get; init; } = string.Empty;
    public string Brand { get; init; } = string.Empty;
    public string Model { get; init; } = string.Empty;
    public string? Type { get; init; }
    public string? Manufacturer { get; init; }
    public string? ManufacturerCountry { get; init; }
    public DateTime? ManufacturerDate { get; init; }
    public string? Description { get; init; }
    public string Kind { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string RiskLevel { get; init; } = string.Empty;
    public DateTime PurchaseDate { get; init; }
    public DateTime InstallationDate { get; init; }
    public DateTime CommissionDate { get; init; }
    public int LifeSpan { get; init; }
    public string Status { get; init; } = string.Empty;
    public decimal PurchaseCost { get; init; }
    public string? RegulatoryCertificateNumber { get; init; }
    public string? Note { get; init; }

    // Navigation: Medical Asset is located at one Location
    public int LocationReadDtoId { get; init; }
    public LocationReadDto? LocationReadDto { get; init; }
}

