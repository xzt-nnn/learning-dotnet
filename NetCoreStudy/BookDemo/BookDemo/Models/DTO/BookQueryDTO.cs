namespace BookDemo.Models.DTO
{
    public class BookQueryDTO
    {
        public string? KeyWord { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
}
