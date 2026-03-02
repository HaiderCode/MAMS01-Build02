// DashboardPermissionMappings.cs
namespace Mams.Core.Constants;

/// <summary>
/// Maps dashboard Category+Label+Action to the corresponding permission constant.
/// </summary>
public static class DashboardPermissionMappings
{
    public static readonly IReadOnlyDictionary<(string Category, string Label, string Action), string> PermissionByCategoryLabelAction =
        new Dictionary<(string, string, string), string>
        {
            // General → Read
            { (DashboardConstants.Categories.General, DashboardConstants.Labels.Dashboard, DashboardConstants.Actions.Read), PermissionsConstants.Dashboard.View },
            { (DashboardConstants.Categories.General, DashboardConstants.Labels.Asset, DashboardConstants.Actions.Read), PermissionsConstants.Asset.View },
            { (DashboardConstants.Categories.General, DashboardConstants.Labels.User, DashboardConstants.Actions.Read), PermissionsConstants.User.View },
            { (DashboardConstants.Categories.General, DashboardConstants.Labels.Report, DashboardConstants.Actions.Read), PermissionsConstants.Report.View },
            { (DashboardConstants.Categories.General, DashboardConstants.Labels.Department, DashboardConstants.Actions.Read), PermissionsConstants.Department.View },
            { (DashboardConstants.Categories.General, DashboardConstants.Labels.Location, DashboardConstants.Actions.Read), PermissionsConstants.Location.View },
            { (DashboardConstants.Categories.General, DashboardConstants.Labels.DepartmentRepresentative, DashboardConstants.Actions.Read), PermissionsConstants.DepartmentRepresentative.View },
            { (DashboardConstants.Categories.General, DashboardConstants.Labels.ServiceTicket, DashboardConstants.Actions.Read),PermissionsConstants.Ticket.View },

            // Managment → Dashboard → Create/Edit/Delete
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.Dashboard, DashboardConstants.Actions.Create), PermissionsConstants.Dashboard.Create },
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.Dashboard, DashboardConstants.Actions.Edit), PermissionsConstants.Dashboard.Edit },
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.Dashboard, DashboardConstants.Actions.Delete), PermissionsConstants.Dashboard.Delete },

             // Management → Asset → Create/Edit/Delete
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.Asset, DashboardConstants.Actions.Create), PermissionsConstants.Asset.Create },
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.Asset, DashboardConstants.Actions.Edit), PermissionsConstants.Asset.Edit },
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.Asset, DashboardConstants.Actions.Delete), PermissionsConstants.Asset.Delete },

            // Management → User → Create/Edit/Delete
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.User, DashboardConstants.Actions.Create), PermissionsConstants.User.Create },
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.User, DashboardConstants.Actions.Edit), PermissionsConstants.User.Edit },
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.User, DashboardConstants.Actions.Delete), PermissionsConstants.User.Delete },

            

           // Management → Report → Create/Edit/Delete
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.Report, DashboardConstants.Actions.Create), PermissionsConstants.Report.Create },
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.Report, DashboardConstants.Actions.Edit), PermissionsConstants.Report.Edit },
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.Report, DashboardConstants.Actions.Delete), PermissionsConstants.Report.Delete },
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.Report, DashboardConstants.Actions.Export), PermissionsConstants.Report.Export },


            // Management → Department → Create/Edit/Delete
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.Department, DashboardConstants.Actions.Create), PermissionsConstants.Department.Create },
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.Department, DashboardConstants.Actions.Edit), PermissionsConstants.Department.Edit },
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.Department, DashboardConstants.Actions.Delete), PermissionsConstants.Department.Delete },

            // Management → Location → Create/Edit/Delete
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.Location, DashboardConstants.Actions.Create), PermissionsConstants.Location.Create },
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.Location, DashboardConstants.Actions.Edit), PermissionsConstants.Location.Edit },
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.Location, DashboardConstants.Actions.Delete), PermissionsConstants.Location.Delete },

            // Management → DepartmentRepresentative → Create/Edit/Delete
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.DepartmentRepresentative, DashboardConstants.Actions.Create), PermissionsConstants.DepartmentRepresentative.Create },
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.DepartmentRepresentative, DashboardConstants.Actions.Edit), PermissionsConstants.DepartmentRepresentative.Edit },
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.DepartmentRepresentative, DashboardConstants.Actions.Delete), PermissionsConstants.DepartmentRepresentative.Delete },

            // Settings → Manage
            { (DashboardConstants.Categories.Settings, DashboardConstants.Labels.EmailTemplate, DashboardConstants.Actions.Manage), PermissionsConstants.Setting.EmailTemplate },
            { (DashboardConstants.Categories.Settings, DashboardConstants.Labels.SystemEmail, DashboardConstants.Actions.Manage), PermissionsConstants.Setting.SystemEmail },
            { (DashboardConstants.Categories.Settings, DashboardConstants.Labels.Notification, DashboardConstants.Actions.Manage), PermissionsConstants.Setting.Notification },
            { (DashboardConstants.Categories.Settings, DashboardConstants.Labels.AdminEmailAddress, DashboardConstants.Actions.Manage), PermissionsConstants.Setting.AdminEmailAddress },
            { (DashboardConstants.Categories.Settings, DashboardConstants.Labels.SystemSettings, DashboardConstants.Actions.Manage), PermissionsConstants.Setting.SystemSettings },
            { (DashboardConstants.Categories.Settings, DashboardConstants.Labels.License, DashboardConstants.Actions.Manage), PermissionsConstants.Setting.License },

            // Management → Tickets → Create/Edit/Delete
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.ServiceTicket, DashboardConstants.Actions.Create), PermissionsConstants.Ticket.Create },
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.ServiceTicket, DashboardConstants.Actions.Edit), PermissionsConstants.Ticket.Edit },
            { (DashboardConstants.Categories.Management, DashboardConstants.Labels.ServiceTicket, DashboardConstants.Actions.Delete), PermissionsConstants.Ticket.Delete },
        };
}
