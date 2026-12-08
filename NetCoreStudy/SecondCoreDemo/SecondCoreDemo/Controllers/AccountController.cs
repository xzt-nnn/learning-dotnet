using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using SecondCoreDemo.Data;
using SecondCoreDemo.Models;
using System.Security.Claims;

namespace SecondCoreDemo.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {

        private readonly AppDbContext _dbContext;
        private readonly PasswordHasher<User> _hasher = new PasswordHasher<User>();

        public AccountController(AppDbContext db)
        {
            _dbContext = db;
        }


        // GET /Account/Login
        //[HttpGet]
        //[AllowAnonymous]          // 自定义特性，见第五步
        //public IActionResult Login(string? returnUrl) => View(new LoginRequest { ReturnUrl = returnUrl });

        // POST /Account/Login
        //[HttpPost]
        //[AllowAnonymous]
        //public async Task<IActionResult> Login([FromBody] LoginRequest request)
        //{
        //    var _hasher = new PasswordHasher<User>();
        //    var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserName == request.UserName);
        //    if (!ModelState.IsValid)
        //    {
        //        return Json(new { success = false, message = "请输入用户名和密码" });
        //    }

        //    if (user == null || _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password)
        //                         == PasswordVerificationResult.Failed)
        //    {
        //        return Json(new { success = false, message = "用户名或密码错误" });
        //    }


        //    var target = (!string.IsNullOrEmpty(request.ReturnUrl) && Url.IsLocalUrl(request.ReturnUrl))
        //        ? request.ReturnUrl
        //        : Url.Action("Index", "Book");

        //    return Json(new { success = true, returnUrl = target });
        //}

        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Book");
            }

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST /Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login(string userName, string password, string? returnUrl)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "请输入用户名和密码");
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            var user = await _dbContext.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserName == userName);

            if (user is null ||
                _hasher.VerifyHashedPassword(user, user.PasswordHash, password)
                    == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "用户名或密码错误");
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            var claims = new List<Claim>
                {
                    new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new(ClaimTypes.Name, user.UserName)
                    // 以后加角色：new(ClaimTypes.Role, "Admin")
                };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            //HttpContext.SignInAsync：框架提供的登录方法
            //框架会自动加密claims，生成认证cookie，发给浏览器
            //后续请求浏览器自动带上这个Cookie，中间件解析后，HttpContext.User就可以拿到ClaimsPrincipal对象，里面就是我们刚才加的Claims
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                //IsPersistent = false：关闭浏览器就过期,true就是持久化Cookie，会按配置的过期事件保存
                new AuthenticationProperties { IsPersistent = false });

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Book");
        }

        // POST /Account/Logout（需要登录才能退出）
        [HttpPost]
        public IActionResult Logout()
        {
            return RedirectToAction("Login");
        }

        // 有权限校验失败时跳这里
        [AllowAnonymous]
        public IActionResult Denied() => View();
    }
}
