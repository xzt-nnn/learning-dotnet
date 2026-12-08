using BookDemo.Models.Commons;
using BookDemo.Models.DTO;
using BookDemo.Models.VO;
using BookDemo.Services;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookDemo.Controllers
{
    [Authorize]
    public class BookController : Controller
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        public async Task<IActionResult> Index([FromQuery] BookQueryDTO query)
        {
            PageResultVO<BookListItemVO> pageResult = await _bookService.GetBookPageAsync(query);
            ViewData["Keyword"] = query.KeyWord;
            return View(pageResult);
        }

        public async Task<IActionResult> Detail(int id)
        {
            BookDetailVO result =await _bookService.getBookDetailInfo(id);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            return View(new BookAddDTO());
        }

        [HttpPost]
        public async Task<IActionResult> Add(BookAddDTO bookAddDTO)
        {
            if (!ModelState.IsValid)
            {
                return View(bookAddDTO);
            }
            int bookId = await _bookService.addBook(bookAddDTO);
            return RedirectToAction("Detail", new { id = bookId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _bookService.deleteBookById(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            BookDetailVO detail = await _bookService.getBookDetailInfo(id);
            BookEditDTO result = detail.Adapt<BookEditDTO>();
            return View(result);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(BookEditDTO bookEditDTO)
        {
            if (!ModelState.IsValid)
            {
                return View(bookEditDTO);
            }

            bool success = await _bookService.EditBook(bookEditDTO);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, "要编辑的图书不存在");
                return View(bookEditDTO);
            }

            BookDetailVO result = await _bookService.getBookDetailInfo(bookEditDTO.Id);
            return View("Detail", result);
        }
    }
}
