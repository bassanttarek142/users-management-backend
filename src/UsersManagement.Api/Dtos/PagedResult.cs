namespace UsersManagement.Api.Dtos;

/// <summary>One page of a list, with the numbers a client needs to draw a pager.</summary>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => (TotalCount + PageSize - 1) / PageSize;
}
