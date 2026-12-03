using System.ComponentModel.DataAnnotations;

namespace SecondCoreDemo.Models.DTO
{
    public class CreateBookDTO
    {
        [Required(ErrorMessage = "请输入书名")]
        [StringLength(100, MinimumLength = 2)]
        public string BookName { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Author { get; set; } = string.Empty;

        [Range(0.01, 99999)]
        public decimal Price { get; set; }

        [Required]
        public int? CategoryId { get; set; }
    }

    public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int Total);
}
