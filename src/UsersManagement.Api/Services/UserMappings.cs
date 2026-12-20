using System.Linq.Expressions;
using UsersManagement.Api.Dtos;
using UsersManagement.Api.Models;

namespace UsersManagement.Api.Services;

/// <summary>Maps users to the shapes the API returns. Role names are always sorted.</summary>
public static class UserMappings
{
    /// <summary>A projection EF Core translates to SQL, so the list query reads only the columns it needs.</summary>
    public static readonly Expression<Func<User, UserSummaryDto>> ToSummary = user => new UserSummaryDto(
        user.Id,
        user.FirstName,
        user.LastName,
        user.Email,
        user.MobileNumber,
        user.Gender,
        user.IsVerified,
        user.IsActive,
        user.Roles.OrderBy(role => role.Name).Select(role => role.Name).ToList());

    /// <summary>Maps a user whose roles are already loaded.</summary>
    public static UserDetailsDto ToDetails(this User user) => new(
        user.Id,
        user.FirstName,
        user.LastName,
        user.Email,
        user.MobileNumber,
        user.BirthDate,
        user.Gender,
        user.Category1,
        user.Category2,
        user.Category3,
        user.Category4,
        user.RegistrationDate,
        user.SubscriptionExpirationDate,
        user.RegistrationCode,
        user.Identifier,
        user.IsVerified,
        user.IsActive,
        user.CreatedAt,
        user.Roles.Select(role => role.Name).Order().ToList());
}
