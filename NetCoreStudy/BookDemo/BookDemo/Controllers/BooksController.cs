using BookDemo.Models.Commons;
using BookDemo.Models.DTO;
using BookDemo.Models.VO;
using BookDemo.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookDemo.Controllers;

[ApiController]//会自动检查ModelState,不合法直接返回400
//public const string AuthenticationScheme = "Bearer";
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public async Task<ActionResult<PageResultVO<BookListItemVO>>> Get([FromQuery] BookQueryDTO query)
    {
        PageResultVO<BookListItemVO> result = await _bookService.GetBookPageAsync(query);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(BookDetailVO),StatusCodes.Status200OK)]//方便swagger
    [ProducesResponseType(StatusCodes.Status404NotFound)]//方便swagger
    public async Task<ActionResult<BookDetailVO>> GetById(int id)
    {
        BookDetailVO result = await _bookService.getBookDetailInfo(id);

        if (result.Id== 0)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(BookDetailVO), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BookDetailVO>> Create(BookAddDTO dto)
    {
        int id = await _bookService.addBook(dto);
        BookDetailVO detail = await _bookService.getBookDetailInfo(id);
        //返回图书详情页
        //第一个参数：目标action的名字
        //第二个参数：生成目标url需要的路由值
        //第三个参数：返回的响应体
        return CreatedAtAction(nameof(GetById), new { id }, detail);
    }

}
