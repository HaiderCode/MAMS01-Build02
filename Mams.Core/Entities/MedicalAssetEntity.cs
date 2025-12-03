// MedicalAssetEntity.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Mams.Core.Enums;

namespace Mams.Core.Entities;

/// <summary>
/// Medical asset master record capturing identification, classification, lifecycle, and costs.
/// </summary>
public class MedicalAssetEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(255, MinimumLength = 6)]
    public string Barcode { get; set; } = null!;

    [Required]
    [StringLength(255)]
    public string Name { get; set; } = null!;

    [Required]
    [StringLength(255)]
    [Display(Name = "Serial Number")]
    public string SerialNumber { get; set; } = null!;

    [Required]
    [StringLength(255)]
    [Display(Name = "Part Number")]
    public string PartNumber { get; set; } = null!;

    [Required]
    [StringLength(255)]
    public string Brand { get; set; } = null!;

    [Required]
    [StringLength(255)]
    public string Model { get; set; } = null!;

    [StringLength(255)]
    public string? Type { get; set; }

    [StringLength(255)]
    public string? Manufacturer { get; set; }

    [StringLength(255)]
    [Display(Name = "Manufacturer Country")]
    public string? ManufacturerCountry { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Manufacturer Date")]
    public DateTime? ManufacturerDate { get; set; }

    [StringLength(1000)]
    [DataType(DataType.MultilineText)]
    public string? Description { get; set; }

    [Display(Name = "Asset Kind")]
    public MedicalAssetKindEnum Kind { get; set; }

    [Display(Name = "Asset Category")]
    public MedicalAssetCategoryEnum Category { get; set; }

    [Display(Name = "Risk Level")]
    public MedicalAssetRiskLevelEnum RiskLevel { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Purchase Date")]
    public DateTime PurchaseDate { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Installation Date")]
    public DateTime InstallationDate { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Commission Date")]
    public DateTime CommissionDate { get; set; }

    [Range(1, 25)]
    [DataType(DataType.Duration)]
    [Display(Name = "Life Span")]
    public int LifeSpan { get; set; } = 1;

    [Display(Name = "Status")]
    public MedicalAssetStatusEnum Status { get; set; }

    [DataType(DataType.Currency)]
    [Display(Name = "Purchase Cost ($)")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal PurchaseCost { get; set; }

    [DataType(DataType.MultilineText)]
    [Display(Name = "Regulatory Certificate Number")]
    public string? RegulatoryCertificateNumber { get; set; }

    [DataType(DataType.MultilineText)]
    public string? Note { get; set; }

    // Constructor defaults for dates (cleaner EF behavior than property initializers)
    public MedicalAssetEntity()
    {
        DateTime now = DateTime.UtcNow;
        PurchaseDate = now;
        InstallationDate = now;
        CommissionDate = now;
        PurchaseCost = 0m;
    }
}
