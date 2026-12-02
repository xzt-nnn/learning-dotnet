using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SecondCoreDemo.Data;
using SecondCoreDemo.Filters;
using SecondCoreDemo.Models;
using SecondCoreDemo.Options;
using SecondCoreDemo.Services;

namespace SecondCoreDemo.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookService _bookService;
        private readonly AppDbContext _dbContext;

        private readonly ILogger<BookController> _logger;


        public BookController(IBookService bookService, AppDbContext dbContext, ILogger<BookController> logger)
        {
            _bookService = bookService;
            _dbContext = dbContext;
            _logger = logger;
        }

        // 构造函数注入DbContext（默认Scoped生命周期）
        [ServiceFilter(typeof(ActionTimeFilter))]
        [AllowAnonymous] // 允许匿名访问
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
            if (ModelState.IsValid)
            {
                _dbContext.Books.Add(book);
                await _dbContext.SaveChangesAsync(); // 提交到数据库！
                return RedirectToAction("Index");
            }
            return View(book);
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

        private async Task LoadCategoriesAsync()
        {
            ViewBag.CategoryList = new SelectList(
                await _dbContext.Categories.ToListAsync(),
                "Id", "CategoryName"
                );
        }
    }
}
