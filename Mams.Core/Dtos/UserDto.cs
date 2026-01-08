// UserDto.cs

using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Dtos;

/// <summary>
/// And any required services like Create, Update, Delete User.
/// </summary>
public record UserBaseDto
{
    [Required, StringLength(50), Display(Name = "First Name")]
    [RegularExpression(@"^\S.*$", ErrorMessage = "First Name cannot start with whitespace.")]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "Middle Name")]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Middle Name cannot start with whitespace.")]
    public string MiddleName { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "Last Name")]
    [RegularExpression(@"^\S.*$", ErrorMessage = "Last Name cannot start with whitespace.")]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(100), EmailAddress]
    public string Email { get; set; } = string.Empty;

    public bool ActiveState { get; set; }

    public bool UserConfirmed { get; set; }

    [StringLength(25)]
    public string? Gender { get; set; }

    public DateTime? BirthDate { get; set; }

    [StringLength(25)]
    public string? Title { get; set; }

    [StringLength(50), Phone]
    public string? PhoneNumber { get; set; }

    [StringLength(50)]
    public string? Position { get; set; }

    [StringLength(255)]
    public string? Address { get; set; }

    [StringLength(50)]
    public string? City { get; set; }

    [StringLength(50)]
    public string? Region { get; set; }

    [StringLength(50)]
    public string? PostalCode { get; set; }

    [StringLength(50)]
    public string? Country { get; set; }

    // Navigation: User Role
    [Required]
    public int RoleId { get; set; }
    public RoleBaseDto? Role { get; set; }
}

// Create Dto
public sealed record UserCreateDto : UserBaseDto
{
    [Required, StringLength(12, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 12 characters.")]
    public string Password { get; set; } = string.Empty;

    [Required, StringLength(12, MinimumLength = 8), Display(Name = "Confirm Password"), Compare(nameof(Password), ErrorMessage = "Password mismatch!")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

// Update Dto
public sealed record UserUpdateDto : UserBaseDto
{
    [Required]
    public int Id { get; set; }
}

// Read Dto
public sealed record UserReadDto
{
    public int Id { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public bool ActiveState { get; init; }
    public bool UserConfirmed { get; init; }
    public string? Title { get; init; }
    public string? Position { get; init; }
    public int RoleId { get; set; }
    public RoleBaseDto? Role { get; set; }
}