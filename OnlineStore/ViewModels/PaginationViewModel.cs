namespace OnlineStore.ViewModels;

public class PaginationViewModel
{
    public int CurrentPage { get; init; } = 1;
    public int PageSize { get; init; } = 12;
    public int TotalCount { get; init; }
    public int TotalPages { get; init; }

    public bool HasPrevious => CurrentPage > 1;
    public bool HasNext => CurrentPage < TotalPages;
    public bool Show => TotalPages > 1;
}
