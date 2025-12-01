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
        /// <summary>General category.</summary>
        public const string General = "general";

        /// <summary>Management category.</summary>
        public const string Management = "management";

        /// <summary>Settings category.</summary>
        public const string Settings = "settings";
    }

    public static class Labels
    {
        /// <summary>Dashboard label.</summary>
        public const string Dashboard = "dashboard";

        /// <summary>Asset label.</summary>
        public const string Asset = "asset";
    }

    public static class Actions
    {
        /// <summary>Read action.</summary>
        public const string Read = "read";

        /// <summary>Create action.</summary>
        public const string Create = "create";

        /// <summary>Edit action.</summary>
        public const string Edit = "edit";

        /// <summary>Delete action.</summary>
        public const string Delete = "delete";
    }

    /// <summary>Returns all dashboard categories.</summary>
    public static IReadOnlyList<string> GetAllDashboardCategories() =>
    [
        Categories.General,
        Categories.Management,
        Categories.Settings,
    ];

    /// <summary>Returns all dashboard labels.</summary>
    public static IReadOnlyList<string> GetAllDashboardLabels() =>
    [
        Labels.Dashboard,
        Labels.Asset,
    ];

    /// <summary>Returns all dashboard actions.</summary>
    public static IReadOnlyList<string> GetAllDashboardActions() =>
    [
        Actions.Create,
        Actions.Edit,
        Actions.Delete,
        Actions.Read,
    ];
}
