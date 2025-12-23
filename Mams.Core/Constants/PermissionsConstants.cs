// PermissionsConstants.cs

namespace Mams.Core.Constants;

/// <summary>
/// Fine-grained permissions used in authorization policies.
/// </summary>
public static class PermissionsConstants
{
    public static class Users
    {
        public const string UserView = "user.view";
        public const string UserCreate = "user.create";
        public const string UserEdit = "user.edit";
        public const string UserDelete = "user.delete";
    }

    public static class Reports
    {
        public const string ReportView = "report.view";
        public const string ReportCreate = "report.create";
        public const string ReportEdit = "report.edit";
        public const string ReportDelete = "report.delete";
        public const string ReportExport = "report.export";
    }

    public static class Settings
    {
        public const string Email = "settings.email";
        public const string Licensing = "settings.licensing";
        public const string Dashboard = "settings.dashboard";
    }

    /// <summary>Returns all defined permissions.</summary>
    public static IReadOnlyList<string> GetAll() =>
        [
            Users.UserView,
            Users.UserCreate,
            Users.UserEdit,
            Users.UserDelete,

            Reports.ReportView,
            Reports.ReportCreate,
            Reports.ReportEdit,
            Reports.ReportDelete,
            Reports.ReportExport,

            Settings.Email,
            Settings.Licensing,
            Settings.Dashboard,
        ];
}
