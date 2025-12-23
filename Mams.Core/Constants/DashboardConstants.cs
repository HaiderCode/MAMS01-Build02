// DashboardConstants.cs

namespace Mams.Core.Constants;

/// <summary>
/// Defines constants for dashboard categories, labels, and actions.
/// Used to configure dashboard cards.
/// </summary>
public static class DashboardConstants
{
    public static class Categories
    {
        public const string General = "general";
        public const string Management = "management";
        public const string Settings = "settings";
    }

    public static class Labels
    {
        public const string Dashboard = "dashboard";
        public const string Asset = "asset";
    }

    public static class Actions
    {
        public const string Read = "read";
        public const string Create = "create";
        public const string Edit = "edit";
        public const string Delete = "delete";
    }

    public static IReadOnlyList<string> GetAllDashboardCategories() =>
    [
        Categories.General,
        Categories.Management,
        Categories.Settings,
    ];

    public static IReadOnlyList<string> GetAllDashboardLabels() =>
    [
        Labels.Dashboard,
        Labels.Asset,
    ];

    public static IReadOnlyList<string> GetAllDashboardActions() =>
    [
        Actions.Create,
        Actions.Edit,
        Actions.Delete,
        Actions.Read,
    ];
}
