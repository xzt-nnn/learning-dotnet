using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using SecondCoreDemo.Data;
using SecondCoreDemo.Models;
using SecondCoreDemo.Models.DTO;

namespace SecondCoreDemo.Controllers;

[ApiController]
[Route("api/books")]
[AllowAnonymous]
public class BooksApiController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ILogger<BooksApiController> _logger;

    public BooksApiController(AppDbContext db, ILogger<BooksApiController> logger)
    {
        _db = db;
        _logger = logger;
    }

    // GET api/books?page=1&pageSize=10
    [HttpGet]
    [EnableRateLimiting("api")]
    public async Task<ActionResult<PagedResult<BookDTO>>> GetList(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);      // 防止一次拉 10 万条

        var query = _db.Books.AsNoTracking();

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(b => b.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new BookDTO
            {
                Id = b.Id,
                BookName = b.BookName,
                Author = b.Author,
                Price = b.Price,
                CategoryId = b.CategoryId,
                CategoryName = b.Category != null ? b.Category.CategoryName : "未分类"
            })
            .ToListAsync(ct);

        return new PagedResult<BookDTO>(items, page, pageSize, total);
    }

    // GET api/books/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDTO>> GetById(int id, CancellationToken ct)
    {
        var dto = await _db.Books
            .AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new BookDTO { /* 同上的投影 */ })
            .FirstOrDefaultAsync(ct);

        return dto is null ? NotFound() : dto;
    }

    // POST api/books
    [HttpPost]
    public async Task<ActionResult<BookDTO>> Create(
        [FromBody] CreateBookDTO dto, CancellationToken ct)
    {
        if (!await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId, ct))
        {
            ModelState.AddModelError(nameof(dto.CategoryId), "分类不存在");
            return ValidationProblem(ModelState);
        }

        if (await _db.Books.AnyAsync(b => b.BookName == dto.BookName, ct))
            return Conflict(new ProblemDetails { Title = "书名已存在", Status = 409 });

        var book = new Book
        {
            BookName = dto.BookName.Trim(),
            Author = dto.Author.Trim(),
            Price = dto.Price,
            CategoryId = dto.CategoryId
        };

        _db.Books.Add(book);
        await _db.SaveChangesAsync(ct);
        _logger.LogInformation("新增图书 {BookId}", book.Id);

        return CreatedAtAction(nameof(GetById), new { id = book.Id },
            new BookDTO { Id = book.Id, BookName = book.BookName, Author = book.Author, Price = book.Price });
    }

    // DELETE api/books/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var rows = await _db.Books.Where(b => b.Id == id).ExecuteDeleteAsync(ct);
        return rows == 0 ? NotFound() : NoContent();
    }
}