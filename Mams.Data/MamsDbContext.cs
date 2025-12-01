// MamsDbContext.cs
using Mams.Core.Entities;

using Microsoft.EntityFrameworkCore;

namespace Mams.Data;

/// <summary>
/// Primary EF Core database context for MAMS01-Build02.
/// Includes DbSets for all core entities and configures relationships.
/// </summary>
public class MamsDbContext(DbContextOptions<MamsDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Users table.
    /// </summary>
    public DbSet<UserEntity> Users { get; set; } = null!;

    /// <summary>
    /// Roles table.
    /// </summary>
    public DbSet<RoleEntity> Roles { get; set; } = null!;

    /// <summary>
    /// Permissions table.
    /// </summary>
    public DbSet<PermissionEntity> Permissions { get; set; } = null!;

    /// <summary>
    /// Role-permission join table.
    /// </summary>
    public DbSet<RolePermissionEntity> RolePermissions { get; set; } = null!;

    /// <summary>
    /// User-permission join table.
    /// </summary>
    public DbSet<UserPermissionEntity> UserPermissions { get; set; } = null!;

    /// <summary>
    /// Dashboard cards table.
    /// </summary>
    public DbSet<DashboardEntity> Dashboards { get; set; } = null!;

    /// <summary>
    /// Medical assets table.
    /// </summary>
    public DbSet<MedicalAssetEntity> MedicalAssets { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // RolePermission (many-to-many join)
        modelBuilder.Entity<RolePermissionEntity>(b =>
        {
            b.HasKey(rp => new { rp.RoleId, rp.PermissionId });
            b.HasOne(rp => rp.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rp => rp.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(rp => rp.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(rp => rp.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // UserPermission (many-to-many join)
        modelBuilder.Entity<UserPermissionEntity>(b =>
        {
            b.HasKey(up => new { up.UserId, up.PermissionId });
            b.HasOne(up => up.User)
                .WithMany(u => u.UserPermissions)
                .HasForeignKey(up => up.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(up => up.Permission)
                .WithMany(p => p.UserPermissions)
                .HasForeignKey(up => up.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
