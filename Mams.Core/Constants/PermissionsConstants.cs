// PermissionsConstants.cs

namespace Mams.Core.Constants;

/// <summary>
/// Fine-grained permissions used in authorization policies.
/// Globally unique names (module.action) to avoid duplicates.
/// </summary>
public static class PermissionsConstants
{
    public static class User
    {
        public const string View = "user.view";
        public const string Edit = "user.edit";
        public const string Create = "user.create";
        public const string Delete = "user.delete";
    }

    public static class Asset
    {
        public const string View = "asset.view";
        public const string Edit = "asset.edit";
        public const string Create = "asset.create";
        public const string Delete = "asset.delete";
    }

    public static class Department
    {
        public const string View = "department.view";
        public const string Edit = "department.edit";
        public const string Create = "department.create";
        public const string Delete = "department.delete";
    }

    public static class Location
    {
        public const string View = "location.view";
        public const string Edit = "location.edit";
        public const string Create = "location.create";
        public const string Delete = "location.delete";
    }

    public static class DepartmentRepresentative
    {
        public const string View = "departmentrepresentative.view";
        public const string Edit = "departmentrepresentative.edit";
        public const string Create = "departmentrepresentative.create";
        public const string Delete = "departmentrepresentative.delete";
    }

    public static class Report
    {
        public const string View = "report.view";
        public const string Edit = "report.edit";
        public const string Create = "report.create";
        public const string Delete = "report.delete";
        public const string Export = "report.export";
    }

    public static class Dashboard
    {
        public const string View = "dashboard.view";
        public const string Edit = "dashboard.edit";
        public const string Create = "dashboard.create";
        public const string Delete = "dashboard.delete";
    }

    public static class Setting
    {
        public const string EmailTemplate = "email.template";
        public const string SystemEmail = "system.email";
        public const string Notification = "notification";
        public const string AdminEmailAddress = "admin.email.address";
        public const string SystemSettings = "system.settings";
        public const string License = "license";
    }

    public static class Ticket
    {
        public const string View = "ticket.view";
        public const string Edit = "ticket.edit";
        public const string Create = "ticket.create";
        public const string Delete = "ticket.delete";
    }

    /// <summary>Returns all defined permissions.</summary>
    public static IReadOnlyList<string> GetAll() =>
    [
        User.View, User.Edit, User.Create, User.Delete,
        Asset.View, Asset.Edit, Asset.Create, Asset.Delete,
        Department.View, Department.Edit, Department.Create, Department.Delete,
        Location.View, Location.Edit, Location.Create, Location.Delete,
        DepartmentRepresentative.View, DepartmentRepresentative.Edit, DepartmentRepresentative.Create, DepartmentRepresentative.Delete,
        Dashboard.View, Dashboard.Edit, Dashboard.Create, Dashboard.Delete,
        Report.View, Report.Edit, Report.Create, Report.Delete, Report.Export,
        Setting.EmailTemplate, Setting.SystemEmail, Setting.Notification, Setting.AdminEmailAddress, Setting.SystemSettings, Setting.License,
        Ticket.View, Ticket.Edit, Ticket.Create, Ticket.Delete,
    ];
}
