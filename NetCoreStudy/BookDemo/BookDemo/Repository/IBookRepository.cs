using BookDemo.Models;
using BookDemo.Models.DTO;

namespace BookDemo.Repository
{
    public interface IBookRepository
    {

        Book? GetBookAllInfo(int id);

        Task<int> CountBooksAsync(string? keyword);

        Task<List<Book>> GetPagedBooksAsync(string? keyword, int skip, int take);

        Task<Book?> getBookDetail(int id);

        void AddBook(Book book);

        Task<int> SaveChangesAsync();

        void DeleteBookById(int id);

        void EditBook(Book book);
    }
}
