// DatabaseInitializerService.cs

using Mams.Core.Constants;
using Mams.Core.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace Mams.Data.Services;

/// <summary>
/// Hosted service that applies migrations and seeds initial data (roles, permissions, dashboard, default admin).
/// Uses Entities only — no dependency on Service layer.
/// </summary>
public sealed class DatabaseInitializerService(IDbContextFactory<MamsDbContext> contextFactory) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);

        try
        {
            // Apply migrations
            await db.Database.MigrateAsync(cancellationToken);

            // Seed roles
            foreach (var roleName in RolesConstants.GetAll())
            {
                if (!await db.Roles.AnyAsync(r => r.RoleName == roleName, cancellationToken))
                {
                    await db.Roles.AddAsync(new RoleEntity { RoleName = roleName.Trim().ToLowerInvariant() }, cancellationToken);
                }
            }

            // Seed permissions
            foreach (var permName in PermissionsConstants.GetAll())
            {
                if (!await db.Permissions.AnyAsync(p => p.PermissionName == permName, cancellationToken))
                {
                    await db.Permissions.AddAsync(new PermissionEntity { PermissionName = permName.Trim().ToLowerInvariant() }, cancellationToken);
                }
            }

            await db.SaveChangesAsync(cancellationToken);

            // Seed role → permissions
            await EnsureRolePermissionsAsync(db, RolesConstants.Admin,
            [
                PermissionsConstants.User.View,
                PermissionsConstants.User.Edit,
                PermissionsConstants.User.Create,
                PermissionsConstants.User.Delete,

                PermissionsConstants.Asset.View,
                PermissionsConstants.Asset.Edit,
                PermissionsConstants.Asset.Create,
                PermissionsConstants.Asset.Delete,

                PermissionsConstants.Department.View,
                PermissionsConstants.Department.Edit,
                PermissionsConstants.Department.Create,
                PermissionsConstants.Department.Delete,

                PermissionsConstants.Location.View,
                PermissionsConstants.Location.Edit,
                PermissionsConstants.Location.Create,
                PermissionsConstants.Location.Delete,

                PermissionsConstants.DepartmentRepresentative.View,
                PermissionsConstants.DepartmentRepresentative.Edit,
                PermissionsConstants.DepartmentRepresentative.Create,
                PermissionsConstants.DepartmentRepresentative.Delete,

                PermissionsConstants.Report.View,
                PermissionsConstants.Report.Edit,
                PermissionsConstants.Report.Create,
                PermissionsConstants.Report.Delete,
                PermissionsConstants.Report.Export,

                PermissionsConstants.Dashboard.View,
                PermissionsConstants.Dashboard.Edit,
                PermissionsConstants.Dashboard.Create,
                PermissionsConstants.Dashboard.Delete,

                PermissionsConstants.Setting.EmailTemplate,
                PermissionsConstants.Setting.SystemEmail,
                PermissionsConstants.Setting.Notification,
                PermissionsConstants.Setting.AdminEmailAddress,
                PermissionsConstants.Setting.SystemSettings,
                PermissionsConstants.Setting.License,

                PermissionsConstants.Ticket.View,
                PermissionsConstants.Ticket.Edit,
                PermissionsConstants.Ticket.Create,
                PermissionsConstants.Ticket.Delete,

            ], cancellationToken);

            await EnsureRolePermissionsAsync(db, RolesConstants.Superuser,
            [
                PermissionsConstants.User.View,
                PermissionsConstants.User.Edit,

                PermissionsConstants.Asset.View,
                PermissionsConstants.Asset.Edit,
                PermissionsConstants.Asset.Create,

                PermissionsConstants.Department.View,
                PermissionsConstants.Department.Edit,

                PermissionsConstants.Location.View,
                PermissionsConstants.Location.Edit,

                PermissionsConstants.DepartmentRepresentative.View,
                PermissionsConstants.DepartmentRepresentative.Edit,

                PermissionsConstants.Report.View,
                PermissionsConstants.Report.Edit,
                PermissionsConstants.Report.Create,
                PermissionsConstants.Report.Export,

                PermissionsConstants.Dashboard.View,
                PermissionsConstants.Dashboard.Edit,

                PermissionsConstants.Ticket.View,
                PermissionsConstants.Ticket.Edit,
                PermissionsConstants.Ticket.Create,
            ], cancellationToken);

            await EnsureRolePermissionsAsync(db, RolesConstants.User,
            [
                PermissionsConstants.User.View,
                PermissionsConstants.User.Edit, // enforce "self-only" at application layer

                PermissionsConstants.Asset.View,

                PermissionsConstants.Department.View,

                PermissionsConstants.Location.View,

                PermissionsConstants.DepartmentRepresentative.View,

                PermissionsConstants.Report.View,
                PermissionsConstants.Report.Create,
                PermissionsConstants.Report.Export,

                PermissionsConstants.Dashboard.View,

                PermissionsConstants.Ticket.View,
                PermissionsConstants.Ticket.Edit,
                PermissionsConstants.Ticket.Create,
            ], cancellationToken);

            await db.SaveChangesAsync(cancellationToken);

            // Seed first admin dashboard action
            var dashboardExists = await db.Dashboards.AnyAsync(
                d => d.Category == DashboardConstants.Categories.Management &&
                     d.Label == DashboardConstants.Labels.Dashboard &&
                     d.Action == DashboardConstants.Actions.Create &&
                     d.Enabled,
                cancellationToken);

            if (!dashboardExists)
            {
                await db.Dashboards.AddAsync(new DashboardEntity
                {
                    Category = DashboardConstants.Categories.Management,
                    Label = DashboardConstants.Labels.Dashboard,
                    Action = DashboardConstants.Actions.Create,
                    Enabled = true,
                    Icon = "bi bi-speedometer2",
                    Route = "/settings/dashboard/manage/create",
                    OwnerPermission = PermissionsConstants.Dashboard.Create,
                    DisplayOrder = 1
                }, cancellationToken);

                await db.SaveChangesAsync(cancellationToken);
            }

            // Seed default admin
            var adminRoleId = await db.Roles
                .Where(r => r.RoleName == RolesConstants.Admin)
                .Select(r => r.Id)
                .FirstAsync(cancellationToken);

            var hasAdmin = await db.Users.AnyAsync(
                u => u.RoleEntityId == adminRoleId && u.ActiveState && u.UserConfirmed,
                cancellationToken);

            if (!hasAdmin)
            {
                // TODO: replace with customer info (Email & Password)
                const string defaultAdminEmail = "admin@mams.local";

                // Precomputed hash for "DefaultAdmin!123"
                const string DefaultAdminPasswordHash = "iZAT21Uyg0x8ZUbSVhS2Ig==.RY9HlBP5l3iquwZQnbIeiOb6m7XPMdwRwnQOlWPbSbE=";

                var defaultAdminUser = new UserEntity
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
                    RoleEntityId = adminRoleId
                };
                await db.Users.AddAsync(defaultAdminUser, cancellationToken);
                await db.SaveChangesAsync(cancellationToken);
            }

            #region (Create default Superuser and User account - FOR DEMO PURPOSES ONLY)
            // <<-------FOR DEMO PURPOSES ONLY - REMOVE IN PRODUCTION----------------------->>
            var SuperuserRoleId = await db.Roles
            .Where(r => r.RoleName == RolesConstants.Superuser)
            .Select(r => r.Id)
            .FirstAsync(cancellationToken);

            var hasSuperuser = await db.Users.AnyAsync(
                u => u.RoleEntityId == SuperuserRoleId && u.ActiveState && u.UserConfirmed,
                cancellationToken);

            if (!hasSuperuser)
            {
                // TODO: replace with customer info (Email & Password)
                const string defaultUserEmail = "suser@mams.local";

                // Precomputed hash for "DefaultAdmin!123"
                const string DefaultUserPasswordHash = "iZAT21Uyg0x8ZUbSVhS2Ig==.RY9HlBP5l3iquwZQnbIeiOb6m7XPMdwRwnQOlWPbSbE=";

                var defaultUser = new UserEntity
                {
                    FirstName = "Default",
                    MiddleName = "System",
                    LastName = "Superuser",
                    Email = defaultUserEmail,
                    EmailNormalized = defaultUserEmail.ToUpperInvariant(),
                    PasswordHash = DefaultUserPasswordHash,
                    ActiveState = true,
                    UserConfirmed = true,
                    CreatedAtUtc = DateTime.UtcNow,
                    RoleEntityId = SuperuserRoleId
                };
                await db.Users.AddAsync(defaultUser, cancellationToken);
                await db.SaveChangesAsync(cancellationToken);
            }

            // <<-------FOR DEMO PURPOSES ONLY - REMOVE IN PRODUCTION----------------------->>
            var userRoleId = await db.Roles
            .Where(r => r.RoleName == RolesConstants.User)
            .Select(r => r.Id)
            .FirstAsync(cancellationToken);

            var hasUser = await db.Users.AnyAsync(
                u => u.RoleEntityId == userRoleId && u.ActiveState && u.UserConfirmed,
                cancellationToken);

            if (!hasUser)
            {
                // TODO: replace with customer info (Email & Password)
                const string defaultUserEmail = "user@mams.local";

                // Precomputed hash for "DefaultAdmin!123"
                const string DefaultUserPasswordHash = "iZAT21Uyg0x8ZUbSVhS2Ig==.RY9HlBP5l3iquwZQnbIeiOb6m7XPMdwRwnQOlWPbSbE=";

                var defaultUser = new UserEntity
                {
                    FirstName = "Default",
                    MiddleName = "System",
                    LastName = "UserOnly",
                    Email = defaultUserEmail,
                    EmailNormalized = defaultUserEmail.ToUpperInvariant(),
                    PasswordHash = DefaultUserPasswordHash,
                    ActiveState = true,
                    UserConfirmed = true,
                    CreatedAtUtc = DateTime.UtcNow,
                    RoleEntityId = userRoleId
                };
                await db.Users.AddAsync(defaultUser, cancellationToken);
                await db.SaveChangesAsync(cancellationToken);
            }
            //<<---------------------------------------------------------------------------->>
            #endregion
        }
        catch (Exception ex)
        {
            // TODO: register exception in AuditLog
            Console.Error.WriteLine($"Database initialization failed: {ex.Message}");
            throw;
        }
    }

    private static async Task EnsureRolePermissionsAsync(
        MamsDbContext db,
        string roleName,
        IEnumerable<string> permissions,
        CancellationToken cancellationToken)
    {
        var role = await db.Roles.FirstAsync(r => r.RoleName == roleName, cancellationToken);

        var existingPermIds = await db.RolePermissions
            .Where(rp => rp.RoleId == role.Id)
            .Select(rp => rp.PermissionId)
            .ToListAsync(cancellationToken);

        var perms = await db.Permissions
            .Where(p => permissions.Contains(p.PermissionName))
            .ToListAsync(cancellationToken);

        foreach (var perm in perms)
        {
            if (!existingPermIds.Contains(perm.Id))
            {
                await db.RolePermissions.AddAsync(new RolePermissionEntity
                {
                    RoleId = role.Id,
                    RoleEntity = role,
                    PermissionId = perm.Id,
                    PermissionEntity = perm
                }, cancellationToken);
            }
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
