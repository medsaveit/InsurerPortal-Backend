namespace InsurerPortal.Application.Models;

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int PageNumber, int PageSize, int TotalCount)
{
    public static PagedResult<T> Empty(int pageNumber = 1, int pageSize = 20) => new([], pageNumber, pageSize, 0);
}
