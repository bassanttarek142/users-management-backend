using System.ComponentModel.DataAnnotations;

namespace UsersManagement.Api.Dtos;

/// <summary>The data needed to create a user.</summary>
public class CreateUserDto
{
    [Required]
    [MaxLength(400)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(400)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Phone]
    [MaxLength(15)]
    public string? MobileNumber { get; set; }

    public DateTime? BirthDate { get; set; }

    [MaxLength(50)]
    public string? Gender { get; set; }

    [MaxLength(100)]
    public string? Category1 { get; set; }

    [MaxLength(100)]
    public string? Category2 { get; set; }

    [MaxLength(100)]
    public string? Category3 { get; set; }

    [MaxLength(100)]
    public string? Category4 { get; set; }

    public DateTime? RegistrationDate { get; set; }

    public DateTime? SubscriptionExpirationDate { get; set; }

    [MaxLength(10)]
    public string? RegistrationCode { get; set; }

    public string? Identifier { get; set; }

    public bool IsVerified { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "Give the user at least one role.")]
    public List<string> Roles { get; set; } = [];

    /// <summary>New users are active unless this is set to false.</summary>
    public bool IsActive { get; set; } = true;
}
