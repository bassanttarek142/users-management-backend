using System.ComponentModel.DataAnnotations;

namespace UsersManagement.Api.Dtos;

/// <summary>
/// The changes to apply to a user. Every field is optional: a field that is left out (or null) keeps its current value.
/// </summary>
public class UpdateUserDto
{
    [MaxLength(400)]
    public string? FirstName { get; set; }

    [MaxLength(400)]
    public string? LastName { get; set; }

    [EmailAddress]
    [MaxLength(255)]
    public string? Email { get; set; }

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

    public bool? IsVerified { get; set; }

    public bool? IsActive { get; set; }

    /// <summary>Replaces all of the user's roles when given.</summary>
    [MinLength(1, ErrorMessage = "Give the user at least one role.")]
    public List<string>? Roles { get; set; }
}
