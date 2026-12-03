using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using SecondCoreDemo.Data;
using SecondCoreDemo.Filters;
using SecondCoreDemo.Models;
using SecondCoreDemo.Options;
using SecondCoreDemo.Services;


namespace SecondCoreDemo.Controllers
{
    [AllowAnonymous]
    public class BookController : Controller
    {
        private readonly IBookService _bookService;
        private readonly AppDbContext _dbContext;

        private readonly ILogger<BookController> _logger;

        private readonly IMemoryCache _cache;          // ① 声明字段

        public BookController(IBookService bookService, AppDbContext dbContext,
                              ILogger<BookController> logger, IMemoryCache cache)  // ② 加参数
        {
            _bookService = bookService;
            _dbContext = dbContext;
            _logger = logger;
            _cache = cache;                            // ③ 赋值
        }


        private const string CategoryCacheKey = "categories:all";

        // 构造函数注入DbContext（默认Scoped生命周期）
        [ServiceFilter(typeof(ActionTimeFilter))]
        [AllowAnonymous] // 不允许匿名访问
        public async Task<IActionResult> Index()
        {

            var list = await _bookService.GetAllWithCategoryAsync();
            _logger.LogInformation("图书列表查询完成，共 {Count} 条", list.Count);
            return View(list);
        }

        // GET 新增页面
        [TypeFilter(typeof(ActionTimeFilter))]

        public async Task<IActionResult> Create()
        {
            await LoadCategoriesAsync();
            return View();
        }
        


        // POST 新增提交
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Book book)
        {
            if(!await _dbContext.Categories.AnyAsync(c=>c.Id==book.CategoryId))
            {
                ModelState.AddModelError("CategoryId", "请选择有效的分类");
            }

            // 保存前友好提示
            if (await _dbContext.Books.AnyAsync(b => b.BookName == book.BookName))
            {
                ModelState.AddModelError("BookName", "书名已存在");
            }

            if (ModelState.IsValid)
            {
                _dbContext.Books.Add(book);
                try
                {
                    await _dbContext.SaveChangesAsync();
                    return Json(new { success = true });
                }
                catch (DbUpdateException ex) when (ex.InnerException is SqlException sql
                                                   && (sql.Number == 2601 || sql.Number == 2627))
                {
                    // 并发下预检查可能失效，唯一约束兜底
                    return Json(new { success = false, message = "书名已存在" });
                }
            }

            var message = string.Join("；", ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage));

            return Json(new { success = false, message });
        }

        // GET 编辑
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _dbContext.Books.FindAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Book book)
        {
            if (ModelState.IsValid)
            {
                _dbContext.Books.Update(book);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(book);
        }

        // 删除
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _dbContext.Books.FindAsync(id);
            if (book != null)
            {
                _dbContext.Books.Remove(book);
                await _dbContext.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }


        private async Task<List<Category>> GetCategoriesCachedAsync()
        {
            return await _cache.GetOrCreateAsync(CategoryCacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10); // 10 分钟必过期
                entry.SlidingExpiration = TimeSpan.FromMinutes(2);              // 2 分钟没人用就过期
                _logger.LogDebug("分类缓存未命中，查询数据库");
                return await _dbContext.Categories.AsNoTracking().ToListAsync();
            }) ?? new List<Category>();
        }

        private async Task LoadCategoriesAsync()
        {
            var categories = await GetCategoriesCachedAsync();
            ViewBag.CategoryList = new SelectList(categories, "Id", "CategoryName");
        }
    }
}
