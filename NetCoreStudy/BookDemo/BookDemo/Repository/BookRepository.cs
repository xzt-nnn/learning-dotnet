using BookDemo.Data;
using BookDemo.Models;
using BookDemo.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace BookDemo.Repository
{

    public class BookRepository : IBookRepository
    {

        private readonly AppDbContext _db;

        public BookRepository(AppDbContext db)
        {
            _db = db;
        }

        public void AddBook(Book book)
        {
            _db.Books.Add(book);
        }

        public async Task<int> CountBooksAsync(string? keyword)
        {
            IQueryable<Book> query = BuildQuery(keyword);
            return await query.CountAsync();
        }

        public void DeleteBookById(int id)
        {
            Book? book = _db.Books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                _db.Books.Remove(book);
            }
        }

        public void EditBook(Book book)
        {
            if (book != null)
            {
               _db.Books.Update(book);
            }
        }

        public Book? GetBookAllInfo(int id)
        {
            return _db.Books.FirstOrDefault(b=>b.Id==id);
        }

        public async Task<Book?> getBookDetail(int id)
        {
            return await _db.Books.FirstOrDefaultAsync(b => b.Id == id);
        }


        public async Task<List<Book>> GetPagedBooksAsync(string? keyword, int skip, int take)
        {
            IQueryable<Book> query = BuildQuery(keyword);

            return await query.AsNoTracking()
                .OrderByDescending(b => b.CreatedAt)
                .ThenByDescending(b => b.Id)
                .Skip(skip)
                .Take(take)
                .ToListAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _db.SaveChangesAsync();
        }

        private IQueryable<Book> BuildQuery(string? keyword)
        {
            IQueryable<Book> query = _db.Books;
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string value = keyword.Trim();
                query = query.Where(b => b.Title.Contains(value)
                || (b.Author != null && b.Author.Contains(value))
                || (b.ISBN != null && b.ISBN.Contains(value)));
                //WHERE Title LIKE N'%value%'
                //   OR(Author IS NOT NULL AND Author LIKE N'%value%')
                //   OR(ISBN IS NOT NULL AND ISBN LIKE N'%value%')
            }
            return query;
        }
    }
}
