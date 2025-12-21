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
    public DbSet<UserEntity> Users { get; set; } = null!;
    public DbSet<RoleEntity> Roles { get; set; } = null!;
    public DbSet<PermissionEntity> Permissions { get; set; } = null!;
    public DbSet<RolePermissionEntity> RolePermissions { get; set; } = null!;
    public DbSet<UserPermissionEntity> UserPermissions { get; set; } = null!;
    public DbSet<DashboardEntity> Dashboards { get; set; } = null!;
    public DbSet<MedicalAssetEntity> MedicalAssets { get; set; } = null!;
    public DbSet<DepartmentEntity> Departments { get; set; } = null!;
    public DbSet<DepartmentRepresentativeEntity> DepartmentRepresentatives { get; set; } = null!;
    public DbSet<LocationEntity> Locations { get; set; } = null!;



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // RolePermission (many-to-many join)
        modelBuilder.Entity<RolePermissionEntity>(b =>
        {
            b.HasKey(rp => new { rp.RoleId, rp.PermissionId });
            b.HasOne(rp => rp.RoleEntity)
                .WithMany(r => r.RolePermissionEntities)
                .HasForeignKey(rp => rp.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(rp => rp.PermissionEntity)
                .WithMany(p => p.RolePermissionEntities)
                .HasForeignKey(rp => rp.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // UserPermission (many-to-many join)
        modelBuilder.Entity<UserPermissionEntity>(b =>
        {
            b.HasKey(up => new { up.UserEntityId, up.PermissionEntityId });
            b.HasOne(up => up.UserEntity)
                .WithMany(u => u.UserPermissionEntities)
                .HasForeignKey(up => up.UserEntityId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(up => up.PermissionEntity)
                .WithMany(p => p.UserPermissionEntities)
                .HasForeignKey(up => up.PermissionEntityId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
