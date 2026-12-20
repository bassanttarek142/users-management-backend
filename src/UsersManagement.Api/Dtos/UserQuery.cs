using System.ComponentModel.DataAnnotations;

namespace UsersManagement.Api.Dtos;

/// <summary>Filters and paging for the user list. Every filter is optional; the ones given must all match.</summary>
public sealed class UserQuery
{
    /// <summary>Part of the full name or the email, case-insensitive.</summary>
    public string? Search { get; set; }

    /// <summary>Exact gender, case-insensitive.</summary>
    public string? Gender { get; set; }

    /// <summary>A role name, case-insensitive. Only users with this role are returned.</summary>
    public string? Role { get; set; }

    public bool? IsVerified { get; set; }

    public bool? IsActive { get; set; }

    /// <summary>The page to return, starting at 1.</summary>
    [Range(1, 1_000_000)]
    public int Page { get; set; } = 1;

    /// <summary>How many users one page holds, from 1 to 100.</summary>
    [Range(1, 100)]
    public int PageSize { get; set; } = 20;
}
