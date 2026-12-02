using SecondCoreDemo.Data;
using SecondCoreDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace SecondCoreDemo.Services
{
    public class BookService : IBookService
    {
        private readonly AppDbContext _db;

        public BookService(AppDbContext db)
        {
            _db = db;
        }

        // Include关联查询
        public async Task<List<Book>> GetAllWithCategoryAsync()
        {
            return await _db.Books
                .Include(b => b.Category)
                .OrderByDescending(b => b.Id)
                .ToListAsync();
        }

        // Where条件查询
        public async Task<List<Book>> GetBooksByPriceAsync(decimal minPrice)
        {
            return await _db.Books
                .Where(b => b.Price >= minPrice)
                .Include(b => b.Category)
                .ToListAsync();
        }

        // 分页 Skip Take
        public async Task<List<Book>> GetPageListAsync(int skip, int take)
        {
            return await _db.Books
                .OrderBy(b => b.Id)
                .Skip(skip)
                .Take(take)
                .ToListAsync();
        }
    }
}
