// MedicalAssetConstant.cs

namespace Mams.Core.Constants;

public static class MedicalAssetConstant
{
    public static class Category
    {
        public const string Imaging = "imaging";
        public const string Laboratory = "laboratory";
        public const string Monitoring = "monitoring";
        public const string Operations = "operations";
        public const string Infrastructure = "infrastructure";
        public const string Other = "other";
    }

    public static IReadOnlyList<string> GetAllCategories() =>
        [
            Category.Imaging,
            Category.Laboratory,
            Category.Monitoring,
            Category.Operations,
            Category.Infrastructure,
            Category.Other,
        ];

    public static class Kind
    {
        public const string Device = "device";
        public const string SurgicalInstrument = "surgical.instrument";
        public const string Furniture = "furniture";
        public const string Consumable = "consumable";
        public const string Tool = "tool";
        public const string Other = "other";
    }

    public static IReadOnlyList<string> GetAllKinds() =>
        [
            Kind.Device,
            Kind.SurgicalInstrument,
            Kind.Furniture,
            Kind.Consumable,
            Kind.Tool,
            Kind.Other,
        ];

    public static class RiskLevel
    {
        public const string Low = "low";
        public const string Medium = "medium";
        public const string High = "high";
        public const string Critical = "critical";
        public const string Other = "other";
    }

    public static IReadOnlyList<string> GetAllRiskLevels() =>
        [
            RiskLevel.Low,
            RiskLevel.Medium,
            RiskLevel.High,
            RiskLevel.Critical,
            RiskLevel.Other,
        ];

    public static class Status
    {
        public const string Active = "active";
        public const string InMaintenance = "in.maintenance";
        public const string Decommissioned = "decommissioned";
        public const string Scrapped = "scrapped";
        public const string Recycled = "recycled";
        public const string Sold = "sold";
        public const string Gifted = "gifted";
        public const string Lent = "lent";
        public const string Pending = "pending";
        public const string Other = "other";
    }
    public static IReadOnlyList<string> GetAllStatuses() =>
        [
            Status.Active,
            Status.InMaintenance,
            Status.Decommissioned,
            Status.Scrapped,
            Status.Recycled,
            Status.Sold,
            Status.Gifted,
            Status.Lent,
            Status.Pending,
            Status.Other,
        ];
}
