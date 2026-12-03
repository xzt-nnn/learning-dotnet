using BookDemo.Models.DTO;
using BookDemo.Models.VO;
using BookDemo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookDemo.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDTO registerDTO)
        {
            if (!ModelState.IsValid)
            {
                return View(registerDTO);
            }

            RegisterResultVO result = await _accountService.RegisterAsync(registerDTO);
            
            if(!result.Success)
            {
                ModelState.AddModelError("UserName", result.Message);
                return View(registerDTO);
            }
            return RedirectToAction("Index", "Home");
        }
    }
}
