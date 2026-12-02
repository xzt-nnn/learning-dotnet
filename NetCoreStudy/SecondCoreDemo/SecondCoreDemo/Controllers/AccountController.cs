using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondCoreDemo.Data;
using SecondCoreDemo.Filters;
using SecondCoreDemo.Models;

namespace SecondCoreDemo.Controllers
{
    public class AccountController : Controller
    {

        private readonly AppDbContext _dbContext;

        public AccountController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET /Account/Login
        [HttpGet]
        [AllowAnonymous]          // 自定义特性，见第五步
        public IActionResult Login(string? returnUrl) => View();

        // POST /Account/Login
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string userName, string password, string? returnUrl)
        {
            var _hasher = new PasswordHasher<User>();
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserName == userName);
            if (user == null || _hasher.VerifyHashedPassword(user, user.PasswordHash, password)
                                 == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "用户名或密码错误");
                return View();
            }

            // 关键：登录成功才写 Session，只放少量标识
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.UserName);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);       // IsLocalUrl 防止开放重定向攻击
            return RedirectToAction("Index", "Book");
        }

        // POST /Account/Logout（需要登录才能退出）
        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
