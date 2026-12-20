using System.ComponentModel.DataAnnotations;

namespace UsersManagement.Api.Models;

public class User
{
    public int Id { get; set; }

    [MaxLength(400)]
    public required string FirstName { get; set; }

    [MaxLength(400)]
    public required string LastName { get; set; }

    [MaxLength(255)]
    public required string Email { get; set; }

    [MaxLength(15)]
    public string? MobileNumber { get; set; }

    /// <summary>When the user was created, in UTC.</summary>
    public DateTime CreatedAt { get; set; }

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

    public bool IsActive { get; set; }

    public ICollection<Role> Roles { get; set; } = [];
}
