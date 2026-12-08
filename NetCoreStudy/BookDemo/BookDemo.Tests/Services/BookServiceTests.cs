using BookDemo.Models;
using BookDemo.Models.Commons;
using BookDemo.Models.DTO;
using BookDemo.Models.VO;
using BookDemo.Repository;
using BookDemo.Services.Impl;
using Microsoft.Extensions.Caching.Memory;
using Moq;

namespace BookDemo.Tests.Services
{
    public class BookServiceTests
    {
        private readonly Mock<IBookRepository> _repoMock;
        private readonly IMemoryCache _cache;
        private readonly BookServiceImpl _service;

        public BookServiceTests()
        {
            _repoMock = new Mock<IBookRepository>();
            // IMemoryCache 的 Get<T>() 是扩展方法，Moq 无法直接拦截，这里用真实实例
            _cache = new MemoryCache(new MemoryCacheOptions());
            _service = new BookServiceImpl(_repoMock.Object, _cache);
        }

        [Fact]
        public async Task GetBookPageAsync_页码为0_自动纠正为1()
        {
            _repoMock.Setup(r => r.CountBooksAsync(null)).ReturnsAsync(5);
            _repoMock.Setup(r => r.GetPagedBooksAsync(null, 0, 10))
                     .ReturnsAsync(new List<Book>());

            BookQueryDTO query = new BookQueryDTO();
            query.KeyWord = null;
            query.PageIndex = 0;
            query.PageSize = 10;

            PageResultVO<BookListItemVO> result = await _service.GetBookPageAsync(query);

            Assert.Equal(1, result.PageIndex);
            // skip 应该按第 1 页算，即 0
            _repoMock.Verify(r => r.GetPagedBooksAsync(null, 0, 10), Times.Once);
        }

        [Fact]
        public async Task GetBookPageAsync_每页条数越界_自动纠正为10()
        {
            _repoMock.Setup(r => r.CountBooksAsync(null)).ReturnsAsync(5);
            _repoMock.Setup(r => r.GetPagedBooksAsync(null, 0, 10))
                     .ReturnsAsync(new List<Book>());

            BookQueryDTO query = new BookQueryDTO();
            query.KeyWord = null;
            query.PageIndex = 1;
            query.PageSize = 3;   // 小于 10，应该被改成 10

            PageResultVO<BookListItemVO> result = await _service.GetBookPageAsync(query);

            Assert.Equal(10, result.PageSize);
        }

        [Fact]
        public async Task GetBookPageAsync_总数0_直接返回空列表且不查数据()
        {
            _repoMock.Setup(r => r.CountBooksAsync("不存在")).ReturnsAsync(0);

            BookQueryDTO query = new BookQueryDTO();
            query.KeyWord = "不存在";
            query.PageIndex = 1;
            query.PageSize = 10;

            PageResultVO<BookListItemVO> result = await _service.GetBookPageAsync(query);

            Assert.Empty(result.Items);
            Assert.Equal(0, result.TotalCount);
            // 没数据就不该再去查列表
            _repoMock.Verify(
                r => r.GetPagedBooksAsync(It.IsAny<string?>(), It.IsAny<int>(), It.IsAny<int>()),
                Times.Never);
        }

        [Fact]
        public async Task GetBookPageAsync_作者为空_列表作者显示空字符串()
        {
            List<Book> books = new List<Book>();
            Book book = new Book();
            book.Id = 1;
            book.Title = "C# 入门";
            book.Author = null;
            book.Price = 59.9m;
            books.Add(book);

            _repoMock.Setup(r => r.CountBooksAsync(null)).ReturnsAsync(1);
            _repoMock.Setup(r => r.GetPagedBooksAsync(null, 0, 10)).ReturnsAsync(books);

            BookQueryDTO query = new BookQueryDTO();
            query.KeyWord = null;
            query.PageIndex = 1;
            query.PageSize = 10;

            PageResultVO<BookListItemVO> result = await _service.GetBookPageAsync(query);

            Assert.Single(result.Items);
            Assert.Equal(string.Empty, result.Items[0].Author);
        }

        [Fact]
        public async Task GetBookDetailInfo_命中缓存_不再查数据库()
        {
            BookDetailVO cached = new BookDetailVO();
            cached.Title = "缓存里的书";
            _cache.Set("book:1", cached);

            BookDetailVO result = await _service.getBookDetailInfo(1);

            Assert.Equal("缓存里的书", result.Title);
            _repoMock.Verify(r => r.getBookDetail(1), Times.Never);
        }

        [Fact]
        public async Task GetBookDetailInfo_未命中缓存_查库后写入缓存()
        {
            Book book = new Book();
            book.Id = 1;
            book.Title = "数据库里的书";
            book.Author = "张三";
            book.Price = 10m;
            book.Stock = 3;

            _repoMock.Setup(r => r.getBookDetail(1)).ReturnsAsync(book);

            BookDetailVO result = await _service.getBookDetailInfo(1);

            Assert.Equal("数据库里的书", result.Title);
            // 编辑页要用这个 Id 提交表单，必须为图书真实 Id
            Assert.Equal(1, result.Id);

            // 第二次调用应该走缓存，不再查库，缓存里同样要有 Id
            BookDetailVO cached = await _service.getBookDetailInfo(1);
            Assert.Equal(1, cached.Id);
            _repoMock.Verify(r => r.getBookDetail(1), Times.Once);
        }

        [Fact]
        public async Task EditBook_图书不存在_返回false且不保存()
        {
            BookEditDTO dto = new BookEditDTO();
            dto.Id = 999;
            dto.Title = "不存在的书";

            _repoMock.Setup(r => r.GetBookAllInfo(999)).Returns((Book?)null);

            bool result = await _service.EditBook(dto);

            Assert.False(result);
            _repoMock.Verify(r => r.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task EditBook_编辑成功_缓存中的详情包含Id()
        {
            Book book = new Book();
            book.Id = 5;
            book.Title = "旧标题";

            BookEditDTO dto = new BookEditDTO();
            dto.Id = 5;
            dto.Title = "新标题";
            dto.Author = "新作者";
            dto.ISBN = "123456";
            dto.Price = 20m;
            dto.Stock = 4;

            _repoMock.Setup(r => r.GetBookAllInfo(5)).Returns(book);

            bool result = await _service.EditBook(dto);

            Assert.True(result);
            Assert.Equal("新标题", book.Title);
            _repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);

            // 详情应命中编辑时写入的缓存，且缓存对象带 Id
            BookDetailVO cached = await _service.getBookDetailInfo(5);
            Assert.Equal(5, cached.Id);
            Assert.Equal("新标题", cached.Title);
            _repoMock.Verify(r => r.getBookDetail(5), Times.Never);
        }
    }
}
