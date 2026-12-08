using System.ComponentModel.DataAnnotations;

namespace BookDemo.Models.DTO
{
    public class BookEditDTO
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "书名不能为空")]
        public string Title { get; set; } = string.Empty;
        [Required(ErrorMessage = "作者不能为空")]
        public string Author { get; set; } = string.Empty;
        [Required(ErrorMessage = "图书编号不能为空")]
        public string ISBN { get; set; } = string.Empty;
        [Required(ErrorMessage = "价格不能为空")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "库存不能为空")]
        public int Stock { get; set; }
    }
}
