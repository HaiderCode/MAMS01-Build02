// UserEntity.cs

using Microsoft.EntityFrameworkCore;

using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Entities;

/// <summary>
/// Represents a system user (employee, admin).
/// Includes identity, authentication, and contact details.
/// </summary>
[Index(nameof(EmailNormalized), IsUnique = true)]
public class UserEntity
{
    /// <summary>
    /// Primary key identifier for the user.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// First name of the user.
    /// </summary>
    [Required, StringLength(50)]
    public string FirstName { get; set; } = null!;

    /// <summary>
    /// Middle name of the user.
    /// </summary>
    [Required, StringLength(50)]
    public string MiddleName { get; set; } = null!;

    /// <summary>
    /// Last name of the user.
    /// </summary>
    [Required, StringLength(50)]
    public string LastName { get; set; } = null!;

    /// <summary>
    /// Password hash (never store plain text).
    /// </summary>
    [MaxLength(512)]
    public string PasswordHash { get; set; } = null!;

    /// <summary>
    /// UTC timestamp of last password change.
    /// </summary>
    public DateTime? PasswordLastChangedUtc { get; set; }

    /// <summary>
    /// User email address.
    /// </summary>
    [Required, StringLength(100), EmailAddress]
    public string Email { get; set; } = null!;

    /// <summary>
    /// Normalized email for uniqueness checks.
    /// </summary>
    [Required, StringLength(100), EmailAddress]
    public string EmailNormalized { get; set; } = null!;

    /// <summary>
    /// Indicates if the user is active (soft delete).
    /// </summary>
    public bool ActiveState { get; set; } = false;

    /// <summary>
    /// Indicates if the user has been confirmed by an admin.
    /// </summary>
    public bool UserConfirmed { get; set; } = false;

    /// <summary>
    /// UTC timestamp when the user was created.
    /// </summary>
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gender of the user (optional).
    /// </summary>
    [StringLength(25)]
    public string? Gender { get; set; }

    /// <summary>
    /// Birth date of the user (optional).
    /// </summary>
    public DateTime? BirthDate { get; set; }

    /// <summary>
    /// Title prefix (e.g., Mr, Dr).
    /// </summary>
    [StringLength(5)]
    public string? Title { get; set; }

    /// <summary>
    /// Contact phone number.
    /// </summary>
    [StringLength(50), Phone]
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Position or job title.
    /// </summary>
    [StringLength(50)]
    public string? Position { get; set; }

    /// <summary>
    /// Street address.
    /// </summary>
    [StringLength(100)]
    public string? Address { get; set; }

    /// <summary>
    /// City of residence.
    /// </summary>
    [StringLength(50)]
    public string? City { get; set; }

    /// <summary>
    /// Region or state.
    /// </summary>
    [StringLength(50)]
    public string? Region { get; set; }

    /// <summary>
    /// Postal code.
    /// </summary>
    [StringLength(50)]
    public string? PostalCode { get; set; }

    /// <summary>
    /// Country of residence.
    /// </summary>
    [StringLength(50)]
    public string? Country { get; set; }

    /// <summary>
    /// Foreign key to the user's role.
    /// </summary>
    public int RoleId { get; set; }

    /// <summary>
    /// Navigation property to the role entity.
    /// </summary>
    public RoleEntity Role { get; set; } = null!;

    /// <summary>
    /// Direct special permissions assigned to the user.
    /// </summary>
    public ICollection<UserPermissionEntity> UserPermissions { get; set; } = [];
}
