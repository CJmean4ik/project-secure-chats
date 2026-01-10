namespace Shared.Abstractions;

public class PaginationList<TData>
{
    public int Page { get; set; }
    public int PageSize { get; set; }

    public bool HasNext { get; set; }
    public bool HasPrevious { get; set; }

    public int ListCount { get; set; }
    public int TotalCount { get; set; }

    public List<TData> List { get; set; }

    public PaginationList(int page, int pageSize, List<TData> list, int totalCount)
    {
        Page = page < 1 ? 1 : page;
        PageSize = pageSize < 1 ? 10 : pageSize;
        List = list;
        TotalCount = totalCount;
        ListCount = list.Count;
        HasPrevious = Page > 1;
        HasNext = Page * PageSize < TotalCount;
    }
}