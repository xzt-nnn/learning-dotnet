using BookDemo.Models;
using BookDemo.Models.Commons;
using BookDemo.Models.DTO;
using BookDemo.Models.VO;

namespace BookDemo.Services
{
    public interface IBookService
    {
        Task<PageResultVO<BookListItemVO>> GetBookPageAsync(BookQueryDTO query);

        Task<BookDetailVO> getBookDetailInfo(int id);

        Task<int> addBook(BookAddDTO bookAddDTO);

        Task<int> deleteBookById(int id);

        /// <summary>编辑图书，返回 false 表示图书不存在</summary>
        Task<bool> EditBook(BookEditDTO bookEditDTO);
    }
}
