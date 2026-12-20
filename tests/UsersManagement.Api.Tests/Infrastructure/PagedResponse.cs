namespace UsersManagement.Api.Tests.Infrastructure;

/// <summary>One page of a list as the API returns it.</summary>
public sealed class PagedResponse<T>
{
    public List<T> Items { get; set; } = [];

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }

    public int TotalPages { get; set; }
}
