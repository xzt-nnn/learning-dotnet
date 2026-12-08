using BookDemo.Models;
using BookDemo.Models.Commons;
using BookDemo.Models.DTO;
using BookDemo.Models.VO;
using BookDemo.Repository;
using Mapster;
using Microsoft.Extensions.Caching.Memory;

namespace BookDemo.Services.Impl
{
    public class BookServiceImpl : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IMemoryCache _memoryCache;

        public BookServiceImpl(IBookRepository bookRepository,IMemoryCache memoryCache)
        {
            _bookRepository = bookRepository;
            _memoryCache = memoryCache;
        }

        public async Task<int> addBook(BookAddDTO bookAddDTO)
        {
            Book book = new Book();
            book.Title = bookAddDTO.Title;
            book.Author = bookAddDTO.Author;
            book.ISBN = bookAddDTO.ISBN;
            book.Price = bookAddDTO.Price;
            book.Stock = bookAddDTO.Stock;
            book.CreatedAt = DateTime.Now;
            book.UpdateTime = DateTime.Now;
            _bookRepository.AddBook(book);
            await _bookRepository.SaveChangesAsync();
            BookDetailVO bookDetailVO = book.Adapt<BookDetailVO>();

            return book.Id;
        }

        public async Task<int> deleteBookById(int id)
        {
            string cacheKey = "book:" + id;
            _bookRepository.DeleteBookById(id);
            if (_memoryCache.Get(cacheKey) != null)
            {
                _memoryCache.Remove(cacheKey);
            }
            return await _bookRepository.SaveChangesAsync();
        }

        public async Task EditBook(BookEditDTO bookEditDTO)
        {
            Book book = _bookRepository.GetBookAllInfo(bookEditDTO.Id);
            book.Title = bookEditDTO.Title;
            book.Author = bookEditDTO.Author;
            book.ISBN = bookEditDTO.ISBN;
            book.Price = bookEditDTO.Price;
            book.Stock = bookEditDTO.Stock;
            book.UpdateTime = DateTime.Now;
            _bookRepository.EditBook(book);
            await _bookRepository.SaveChangesAsync();
            string cahceKey = "book:" + book.Id;
            BookDetailVO detail = book.Adapt<BookDetailVO>();
            _memoryCache.Set(cahceKey, detail);
            
        }

        public async Task<BookDetailVO> getBookDetailInfo(int id)
        {
            string cacheKey = "book:" + id;
            BookDetailVO? cache =  _memoryCache.Get<BookDetailVO>(cacheKey);
            if (cache != null)
            {
                return cache;
            }

            Book? book =await _bookRepository.getBookDetail(id);
            if (book == null)
            {
                return new BookDetailVO();
            }
            
            BookDetailVO bookDetail = new BookDetailVO();
            bookDetail.Title = book.Title;
            bookDetail.Author = book.Author;
            bookDetail.ISBN = book.ISBN;
            bookDetail.Stock = book.Stock;
            bookDetail.Price = book.Price;
            _memoryCache.Set(cacheKey, bookDetail);
            return bookDetail;
        }

        public async Task<PageResultVO<BookListItemVO>> GetBookPageAsync(BookQueryDTO query)
        {
            string? keyword = query.KeyWord;
            int pageIndex = query.PageIndex;
            int pageSize = query.PageSize;
            if (pageIndex <= 0)
            {
                pageIndex = 1;
            }
            if(pageSize<10 || pageSize > 100)
            {
                pageSize = 10;
            }

            int total = await _bookRepository.CountBooksAsync(keyword);
            if (total == 0)
            {
                List<BookListItemVO> emptyList = new List<BookListItemVO>();
                return PageResultVO<BookListItemVO>.Create(emptyList, 0, pageIndex, pageSize);
            }

            int skip = (pageIndex - 1) * pageSize;
            List<Book> bookList = await _bookRepository.GetPagedBooksAsync(keyword, skip, pageSize);

            List<BookListItemVO> BookItemList = new List<BookListItemVO>();
            foreach(Book book in bookList)
            {
                BookListItemVO item = new BookListItemVO();
                item.Id = book.Id;
                item.Title = book.Title;
                item.Author = string.Empty;
                if (!string.IsNullOrWhiteSpace(book.Author))
                {
                    item.Author = book.Author;
                }
                item.Price = book.Price;
                BookItemList.Add(item);
            }
            PageResultVO<BookListItemVO> result =
                PageResultVO<BookListItemVO>.Create(BookItemList, total, pageIndex, pageSize);

            return result;
        }
    }
}
