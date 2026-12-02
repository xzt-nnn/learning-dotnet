using Microsoft.EntityFrameworkCore;
using SecondCoreDemo.Data;
using SecondCoreDemo.Models;
using SecondCoreDemo.Services;
using Xunit;

namespace UnitTest
{
    public class BookServiceTest
    {
        private AppDbContext CreateTestDbContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            var db = new AppDbContext(options);

            // 种子数据，每次新建上下文自动填充
            db.Categories.Add(new Category { Id = 1, CategoryName = "文学" });
            db.Categories.Add(new Category { Id = 2, CategoryName = "科技" });

            db.Books.Add(new Book { Id = 1, BookName = "三体", Author = "刘慈欣", Price = 59, CategoryId = 2 });
            db.Books.Add(new Book { Id = 2, BookName = "围城", Author = "钱钟书", Price = 35, CategoryId = 1 });
            db.Books.Add(new Book { Id = 3, BookName = "朝花夕拾", Author = "鲁迅", Price = 22, CategoryId = 1 });

            db.SaveChanges();
            return db;
        }

        [Fact]
        public async Task GetAllWithCategoryAsync_ShouldLoadCategory()
        {
            // Arrange
            using var db = CreateTestDbContext("TestDb1");
            IBookService service = new BookService(db);

            // Act
            var list = await service.GetAllWithCategoryAsync();

            // Assert
            Assert.Equal(3, list.Count);
            // Include生效，导航属性不为null
            Assert.NotNull(list[0].Category);
            Assert.Equal("文学", list[0].Category.CategoryName);
        }

        /// <summary>
        /// 测试Where价格筛选
        /// </summary>
        [Fact]
        public async Task GetBooksByPriceAsync_Min30_ReturnTwoBooks()
        {
            using var db = CreateTestDbContext("TestDb2");
            IBookService service = new BookService(db);

            var list = await service.GetBooksByPriceAsync(30);

            Assert.Equal(2, list.Count);
            Assert.Contains(list, b => b.BookName == "三体");
            Assert.Contains(list, b => b.BookName == "围城");
        }

        /// <summary>
        /// 测试分页 Skip Take
        /// </summary>
        [Fact]
        public async Task GetPageListAsync_Skip1Take2_ReturnTwo()
        {
            using var db = CreateTestDbContext("TestDb3");
            IBookService service = new BookService(db);

            var list = await service.GetPageListAsync(skip: 1, take: 2);

            Assert.Equal(2, list.Count);
        }
    }
}
