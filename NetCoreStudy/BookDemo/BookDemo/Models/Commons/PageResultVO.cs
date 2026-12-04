namespace BookDemo.Models.Commons
{
    public class PageResultVO<T>
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public List<T> Items { get; set; } = new List<T>();

        public static PageResultVO<T> Create(List<T> items, int totalCount, int pageIndex, int pageSize)
        {
            PageResultVO<T> result = new PageResultVO<T>();
            result.Items = items;
            result.TotalCount = totalCount;
            result.PageIndex = pageIndex;
            result.PageSize = pageSize;
            result.TotalPages = 0;

            if (pageSize > 0)
            {
                result.TotalPages = (totalCount + pageSize - 1) / pageSize;
            }

            return result;
        }
    }
}
