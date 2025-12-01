// DatabaseInitializerService.cs
using Mams.Core.Constants;
using Mams.Core.Entities;
using Mams.Data;
using Mams.Service.Interfaces;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Mams.Service.Services;

/// <summary>
/// Hosted service that applies migrations and seeds initial data (roles, permissions, dashboard, default admin).
/// </summary>
public class DatabaseInitializerService(IServiceProvider serviceProvider, IPasswordHasherService passwordHasher) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using AsyncServiceScope scope = serviceProvider.CreateAsyncScope();
        MamsDbContext db = scope.ServiceProvider.GetRequiredService<MamsDbContext>();

        try
        {
            // Apply migrations
            await db.Database.MigrateAsync(cancellationToken);

            // Seed roles
            foreach (var roleName in RolesConstants.GetAll())
            {
                var roleExists = await db.Roles.AnyAsync(r => r.RoleName == roleName, cancellationToken);
                if (!roleExists)
                {
                    RoleEntity newRole = new() { RoleName = roleName };
                    await db.Roles.AddAsync(newRole, cancellationToken);
                }
            }

            // Seed permissions
            foreach (string permName in PermissionsConstants.GetAll())
            {
                bool permExists = await db.Permissions.AnyAsync(p => p.PermissionName == permName, cancellationToken);
                if (!permExists)
                {
                    PermissionEntity newPerm = new() { PermissionName = permName };
                    await db.Permissions.AddAsync(newPerm, cancellationToken);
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
                PermissionsConstants.Users.UserEdit, // Only himself, TODO: enforce at component level
                PermissionsConstants.Reports.ReportView,
                PermissionsConstants.Reports.ReportCreate,
                PermissionsConstants.Reports.ReportEdit,
                PermissionsConstants.Reports.ReportExport
            }, cancellationToken);

            await db.SaveChangesAsync(cancellationToken);

            // Seed first admin dashboard action
            DashboardEntity? dashActionExist = await db.Dashboards.FirstOrDefaultAsync(
                d => d.Category == DashboardConstants.Categories.Settings &&
                     d.Label == DashboardConstants.Labels.Dashboard &&
                     d.Action == DashboardConstants.Actions.Create &&
                     d.Enabled,
                cancellationToken);

            if (dashActionExist is null)
            {
                DashboardEntity dashboard = new()
                {
                    Category = DashboardConstants.Categories.Settings,
                    Label = DashboardConstants.Labels.Dashboard,
                    Action = DashboardConstants.Actions.Create,
                    Enabled = true,
                    Icon = "bi bi-speedometer2",
                    Route = "/settings/dashboard/create",
                    OwnerPermission = PermissionsConstants.Settings.ManageDashboard
                };
                await db.Dashboards.AddAsync(dashboard, cancellationToken);
                await db.SaveChangesAsync(cancellationToken);
            }

            // Seed default admin
            UserEntity? existingDefaultAdmin = await db.Users.FirstOrDefaultAsync(
                u => u.Role.RoleName == RolesConstants.Admin &&
                     u.ActiveState &&
                     u.UserConfirmed,
                cancellationToken);

            if (existingDefaultAdmin is null)
            {
                var defaultAdminEmail = "admin@mams.local"; // TODO: replace with customer info
                RoleEntity defaultAdminRole = await db.Roles.FirstAsync(r => r.RoleName == RolesConstants.Admin, cancellationToken);

                UserEntity defaultAdminUser = new()
                {
                    FirstName = "Default",
                    MiddleName = "System",
                    LastName = "Admin",
                    Email = defaultAdminEmail,
                    EmailNormalized = defaultAdminEmail.ToUpperInvariant(),
                    PasswordHash = passwordHasher.HashPassword("DefaultAdmin!123"),
                    ActiveState = true,
                    UserConfirmed = true,
                    CreatedAtUtc = DateTime.UtcNow,
                    RoleId = defaultAdminRole.Id,
                    Role = defaultAdminRole,
                };

                await db.Users.AddAsync(defaultAdminUser, cancellationToken);
                await db.SaveChangesAsync(cancellationToken);
            }
        }
        catch (Exception)
        {
            // TODO: register exception in AuditLog
            throw;
        }
    }

    /// <summary>
    /// Ensures the specified role has the given permissions.
    /// </summary>
    private static async Task EnsureRolePermissionsAsync(
        MamsDbContext db,
        string roleName,
        IEnumerable<string> permissions,
        CancellationToken cancellationToken)
    {
        RoleEntity role = await db.Roles.FirstAsync(r => r.RoleName == roleName, cancellationToken);

        foreach (var permName in permissions)
        {
            PermissionEntity perm = await db.Permissions.FirstAsync(p => p.PermissionName == permName, cancellationToken);

            var exists = await db.RolePermissions.AnyAsync(rp => rp.RoleId == role.Id &&
                                                                  rp.PermissionId == perm.Id,
                                                                  cancellationToken);

            if (!exists)
            {
                RolePermissionEntity newRolePerm = new()
                {
                    RoleId = role.Id,
                    Role = role,
                    PermissionId = perm.Id,
                    Permission = perm,
                };
                await db.RolePermissions.AddAsync(newRolePerm, cancellationToken);
            }
        }
    }

    /// <summary>
    /// No work required for stop in hosted initialization.
    /// </summary>
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
