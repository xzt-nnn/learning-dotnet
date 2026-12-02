using SecondCoreDemo.Models;

namespace SecondCoreDemo.Services
{
    public interface IBookService
    {
        Task<List<Book>> GetAllWithCategoryAsync();
        Task<List<Book>> GetBooksByPriceAsync(decimal minPrice);
        Task<List<Book>> GetPageListAsync(int skip, int take);
    }
}
