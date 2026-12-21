namespace ExamPortal.Models
{
    // One page of a list plus the paging information
    public class PagedList<T>
    {
        public const int PageSize = 10;

        public List<T> Items { get; set; }
        public int Page { get; set; }
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }

        public PagedList(List<T> items, int page, int totalPages, int totalCount)
        {
            Items = items;
            Page = page;
            TotalPages = totalPages;
            TotalCount = totalCount;
        }

        // Takes only the requested page from the database (Skip/Take); an out of range page is corrected
        public static PagedList<T> Create(IQueryable<T> source, int page)
        {
            int totalCount = source.Count();
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
            page = Math.Min(Math.Max(page, 1), totalPages);
            var items = source.Skip((page - 1) * PageSize).Take(PageSize).ToList();
            return new PagedList<T>(items, page, totalPages, totalCount);
        }

        // Same paging information with the items converted (for example Model -> ViewModel)
        public PagedList<TResult> WithItems<TResult>(List<TResult> items)
        {
            return new PagedList<TResult>(items, Page, TotalPages, TotalCount);
        }
    }
}
