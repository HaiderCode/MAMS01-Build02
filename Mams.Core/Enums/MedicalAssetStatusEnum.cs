// MedicalAssetStatusEnum.cs
namespace Mams.Core.Enums;

/// <summary>
/// Lifecycle status of a medical asset.
/// </summary>
public enum MedicalAssetStatusEnum
{
    Active,
    InMaintenance,
    Decommissioned,
    Scrapped,
    Recycled,
    Sold,
    Gifted,
    Lent,
    Other
}
