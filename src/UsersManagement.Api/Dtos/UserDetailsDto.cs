namespace UsersManagement.Api.Dtos;

/// <summary>Everything the API stores about a user.</summary>
public sealed record UserDetailsDto(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string? MobileNumber,
    DateTime? BirthDate,
    string? Gender,
    string? Category1,
    string? Category2,
    string? Category3,
    string? Category4,
    DateTime? RegistrationDate,
    DateTime? SubscriptionExpirationDate,
    string? RegistrationCode,
    string? Identifier,
    bool IsVerified,
    bool IsActive,
    DateTime CreatedAt,
    IReadOnlyList<string> Roles);
