// DatabaseInitializerService.cs
using Mams.Core.Constants;
using Mams.Core.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Mams.Data.Services;

/// <summary>
/// Hosted service that applies migrations and seeds initial data (roles, permissions, dashboard, default admin).
/// Uses Entities only — no dependency on Service layer.
/// </summary>
public class DatabaseInitializerService(IServiceProvider serviceProvider) : IHostedService
{
    // Precomputed hash for "DefaultAdmin!123"
    // Generated once using PasswordHasherService, then stored here.
    private const string DefaultAdminPasswordHash =
        "iZAT21Uyg0x8ZUbSVhS2Ig==.RY9HlBP5l3iquwZQnbIeiOb6m7XPMdwRwnQOlWPbSbE=";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using AsyncServiceScope scope = serviceProvider.CreateAsyncScope();
        MamsDbContext db = scope.ServiceProvider.GetRequiredService<MamsDbContext>();

        try
        {
            // Apply migrations
            await db.Database.MigrateAsync(cancellationToken);

            // Seed roles
            foreach (string roleName in RolesConstants.GetAll())
            {
                if (!await db.Roles.AnyAsync(r => r.RoleName == roleName, cancellationToken))
                {
                    await db.Roles.AddAsync(new RoleEntity { RoleName = roleName }, cancellationToken);
                }
            }

            // Seed permissions
            foreach (string permName in PermissionsConstants.GetAll())
            {
                if (!await db.Permissions.AnyAsync(p => p.PermissionName == permName, cancellationToken))
                {
                    await db.Permissions.AddAsync(new PermissionEntity { PermissionName = permName }, cancellationToken);
                }
            }
            await db.SaveChangesAsync(cancellationToken);

            // Seed role → permissions
            await EnsureRolePermissionsAsync(db, RolesConstants.Admin, new[]
            {
                PermissionsConstants.Users.UserView,
                PermissionsConstants.Users.UserCreate,
                PermissionsConstants.Users.UserEdit,
                PermissionsConstants.Users.UserDelete,
                PermissionsConstants.Reports.ReportView,
                PermissionsConstants.Reports.ReportCreate,
                PermissionsConstants.Reports.ReportEdit,
                PermissionsConstants.Reports.ReportDelete,
                PermissionsConstants.Reports.ReportExport,
                PermissionsConstants.Settings.ManageLicensing,
                PermissionsConstants.Settings.ManageEmail,
                PermissionsConstants.Settings.ManageDashboard
            }, cancellationToken);

            await EnsureRolePermissionsAsync(db, RolesConstants.SuperUser, new[]
            {
                PermissionsConstants.Users.UserView,
                PermissionsConstants.Users.UserEdit,
                PermissionsConstants.Reports.ReportView,
                PermissionsConstants.Reports.ReportCreate,
                PermissionsConstants.Reports.ReportEdit,
                PermissionsConstants.Reports.ReportExport
            }, cancellationToken);

            await EnsureRolePermissionsAsync(db, RolesConstants.User, new[]
            {
                PermissionsConstants.Users.UserView,
                PermissionsConstants.Users.UserEdit, // enforce "self-only" at application layer
                PermissionsConstants.Reports.ReportView,
                PermissionsConstants.Reports.ReportCreate,
                PermissionsConstants.Reports.ReportEdit,
                PermissionsConstants.Reports.ReportExport
            }, cancellationToken);

            await db.SaveChangesAsync(cancellationToken);

            // Seed first admin dashboard action
            if (await db.Dashboards.FirstOrDefaultAsync(
                d => d.Category == DashboardConstants.Categories.Settings &&
                     d.Label == DashboardConstants.Labels.Dashboard &&
                     d.Action == DashboardConstants.Actions.Create &&
                     d.Enabled,
                cancellationToken) is null)
            {
                await db.Dashboards.AddAsync(new DashboardEntity
                {
                    Category = DashboardConstants.Categories.Settings,
                    Label = DashboardConstants.Labels.Dashboard,
                    Action = DashboardConstants.Actions.Create,
                    Enabled = true,
                    Icon = "bi bi-speedometer2",
                    Route = "/settings/dashboard/create",
                    OwnerPermission = PermissionsConstants.Settings.ManageDashboard
                }, cancellationToken);

                await db.SaveChangesAsync(cancellationToken);
            }

            // Seed default admin
            if (await db.Users.FirstOrDefaultAsync(
                u => u.Role.RoleName == RolesConstants.Admin &&
                     u.ActiveState &&
                     u.UserConfirmed,
                cancellationToken) is null)
            {
                string defaultAdminEmail = "admin@mams.local"; // TODO: replace with customer info
                RoleEntity defaultAdminRole = await db.Roles.FirstAsync(r => r.RoleName == RolesConstants.Admin, cancellationToken);

                UserEntity defaultAdminUser = new()
                {
                    FirstName = "Default",
                    MiddleName = "System",
                    LastName = "Admin",
                    Email = defaultAdminEmail,
                    EmailNormalized = defaultAdminEmail.ToUpperInvariant(),
                    PasswordHash = DefaultAdminPasswordHash,
                    ActiveState = true,
                    UserConfirmed = true,
                    CreatedAtUtc = DateTime.UtcNow,
                    RoleId = defaultAdminRole.Id,
                    Role = defaultAdminRole
                };

                await db.Users.AddAsync(defaultAdminUser, cancellationToken);
                await db.SaveChangesAsync(cancellationToken);
            }
        }
        catch
        {
            // TODO: register exception in AuditLog
            throw;
        }
    }

    private static async Task EnsureRolePermissionsAsync(
        MamsDbContext db,
        string roleName,
        IEnumerable<string> permissions,
        CancellationToken cancellationToken)
    {
        RoleEntity role = await db.Roles.FirstAsync(r => r.RoleName == roleName, cancellationToken);

        foreach (string permName in permissions)
        {
            PermissionEntity perm = await db.Permissions.FirstAsync(p => p.PermissionName == permName, cancellationToken);

            bool exists = await db.RolePermissions.AnyAsync(
                rp => rp.RoleId == role.Id && rp.PermissionId == perm.Id,
                cancellationToken);

            if (!exists)
            {
                await db.RolePermissions.AddAsync(new RolePermissionEntity
                {
                    RoleId = role.Id,
                    Role = role,
                    PermissionId = perm.Id,
                    Permission = perm
                }, cancellationToken);
            }
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
