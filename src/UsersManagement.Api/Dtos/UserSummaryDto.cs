namespace UsersManagement.Api.Dtos;

/// <summary>A user as shown in the user list.</summary>
public sealed record UserSummaryDto(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string? MobileNumber,
    string? Gender,
    bool IsVerified,
    bool IsActive,
    IReadOnlyList<string> Roles);
